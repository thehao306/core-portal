function SlideShow_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                //_tablePage.ajax.reload(null, false);
                $("#SlideShow").load($("#SlideShow").attr("action"));
                response.status = undefined;
                var urlAction = $("#ModalContent #modal_" + formId + " form").attr("action");
                $("#ModalContent #modal_" + formId + " #modal-content").load(urlAction, function (data, textStatus, xhr) {
                    _initElement();
                });
            }
        } else {
            $("#ModalContent #modal_" + formId).modal("hide");
            $("#ModalContent #modal_" + formId).on("hidden.bs.modal",
                function () {
                    if (response.status != undefined) {
                        eval(response.message);
                        $("#SlideShow").load($("#SlideShow").attr("action"));
                        //_tablePage.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

jQuery(function ($) {
    $('#gallery .h-100.w-100').css('pointer-events', 'none');
    var pswpElement = document.querySelector('.pswp');
    var items = null;
    var triggerBtns = document.querySelectorAll('.show-lightbox');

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

              getThumbBoundsFn: function (index) {
                  var thumbnail = items[index].ref,
                    pageYScroll = window.pageYOffset || document.documentElement.scrollTop,
                    rect = thumbnail.getBoundingClientRect()

                  return {
                      x: rect.left,
                      y: rect.top + pageYScroll,
                      w: rect.width
                  }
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
          gallery.init()
      }) // click
});