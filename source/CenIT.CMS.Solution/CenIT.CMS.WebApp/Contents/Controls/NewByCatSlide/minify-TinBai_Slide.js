(function () {
    function initTinBaiSlide(target) {
        if (typeof $ === 'undefined' || typeof $.fn.slick !== 'function') return;
        var $targets = target ? $(target) : $('.tinbai_slide');
        $targets.each(function () {
            var $this = $(this);
            if ($this.hasClass('slick-initialized')) return;
            if ($this.children('.item').length === 0) return;
            $this.slick({
                dots: false,
                autoplay: true,
                autoplaySpeed: 3000,
                arrows: true,
                infinite: true,
                speed: 500,
                slidesToShow: 5,
                slidesToScroll: 1,
                lazyLoad: 'ondemand',
                draggable: true,
                prevArrow: '<button type="button" class="slick-prev" aria-label="Previous"><i class="fa fa-angle-left" aria-hidden="true"></i></button>',
                nextArrow: '<button type="button" class="slick-next" aria-label="Next"><i class="fa fa-angle-right" aria-hidden="true"></i></button>',
                responsive: [
                    {
                        breakpoint: 1000,
                        settings: {
                            slidesToShow: 3,
                            slidesToScroll: 1,
                            adaptiveHeight: true
                        }
                    },
                    {
                        breakpoint: 600,
                        settings: {
                            slidesToShow: 1,
                            slidesToScroll: 1,
                            arrows: false
                        }
                    }
                ]
            });
        });
    }

    window.initTinBaiSlide = initTinBaiSlide;

    if (typeof $ !== 'undefined') {
        $(document).ready(function () { initTinBaiSlide(); });
        $(document).ajaxComplete(function () { initTinBaiSlide(); });
        initTinBaiSlide();
    } else {
        document.addEventListener('DOMContentLoaded', function () { initTinBaiSlide(); });
    }
})();