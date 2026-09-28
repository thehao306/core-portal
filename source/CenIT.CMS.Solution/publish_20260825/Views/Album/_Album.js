jQuery(function ($) {

    // set pointer-events to none for dark layers that appear on hover above dark images
    $('#gallery .h-100.w-100').css('pointer-events', 'none')
    //.pswp__button, .pswp__button--arrow--left::before, .pswp__button--arrow--right::before {background-image: svg;}

    var pswpElement = document.querySelector('.pswp')

    var items = null // the items to be used in the lightbox

    var triggerBtns = document.querySelectorAll('.show-lightbox') // these are the buttons/images that are supposed to trigger lightbox for each image when clicked

    var mouseUsed = false;
    $('body').on('mousedown', '.pswp__scroll-wrap', function (event) {
        // On mousedown, temporarily remove the transition class in preparation for swipe.     $(this).children('.pswp__container_transition').removeClass('pswp__container_transition');
    }).on('mousedown', '.pswp__button--arrow--left, .pswp__button--arrow--right', function (event) {
        // Exlude navigation arrows from the above event.
        event.stopPropagation();
    }).on('mousemove.detect', function (event) {
        // Detect mouseUsed before as early as possible to feed PhotoSwipe
        mouseUsed = true;
        $('body').off('mousemove.detect');
    });

    // and each time we click an image/button to open lightbox, it should be initialized ... this is how the plugin works
    $(triggerBtns)
    .on('click', function (e) {
        e.preventDefault()

        if (items == null) {
            items = []
            $('#gallery img[data-size]').each(function (index, img) {
                var size = img.getAttribute('data-size').split(/\D/)
                items.push({
                    src: img.src.replace('/thumb', '/'),
                    w: size[0],
                    h: size[1],
                    ref: img,
                    title: img.getAttribute('alt') || 'Image ' + (index + 1) + ' caption'
                })
                triggerBtns[index].setAttribute('data-index', index)
            })
        }

        var options = {
            index: +this.getAttribute('data-index'),

            bgOpacity: 0.8,
            history: false,
            closeOnScroll: false,
            showHideAnimationType: 'fade',
            getThumbBoundsFn: function (index) {
                var thumbnail = items[index].ref,
                    pageYScroll = window.pageYOffset || document.documentElement.scrollTop,
                    rect = thumbnail.getBoundingClientRect()

                return { x: rect.left, y: rect.top + pageYScroll, w: rect.width }
            },
            addCaptionHTMLFn: function (item, captionEl) {
                if (!item.title) {
                    return false
                }
                captionEl.children[0].innerHTML = item.title
                return true
            }
        }

        var gallery = new PhotoSwipe(pswpElement, PhotoSwipeUI_Default, items, options)
        // Transition Manager function (triggers only on mouseUsed)
        function transitionManager() {

            // Create var to store slide index
            var currentSlide = options.index;

            // Listen for photoswipe change event to re-apply transition class
            gallery.listen('beforeChange', function () {

                // Only apply transition class if difference between last and next slide is < 2
                // If difference > 1, it means we are at the loop seam.
                var transition = Math.abs(gallery.getCurrentIndex() - currentSlide) < 2;

                // Apply transition class depending on above
                $('.pswp__container').toggleClass('pswp__container_transition', transition);

                var currentImg = gallery.getItemAt(gallery.getCurrentIndex());
                var imgId = $(currentImg.ref).attr('id');
                _updateView(imgId);

                // Update currentSlide
                currentSlide = gallery.getCurrentIndex();
            });
        }

        // Only apply transition manager functionality if mouse
        if (mouseUsed) {
            transitionManager();
        } else {
            gallery.listen('mouseUsed', function () {
                mouseUsed = true;
                transitionManager();
                var currentImg = gallery.getItemAt(currentSlide);

            });
        }

        // init your gallery per usual
        gallery.init();

    });
});

function _updateView(imgId) {
    $.ajax({
        type: "POST",
        contentType: "application/json",
        dataType: "json",
        url: '/Album/ViewPhoto/' + imgId,
        success: function (data) {
            if (data.status) {
                var countViews = parseInt($('span#view_{0}'.format(imgId)).attr("views"));
                $('span#view_{0}'.format(imgId)).attr("views", countViews + 1);
                $('span#view_{0}'.format(imgId)).html('<i class="fas fa-eye"></i>&nbsp;{0}'.format(countViews + 1));
            }
        }        
    });
}