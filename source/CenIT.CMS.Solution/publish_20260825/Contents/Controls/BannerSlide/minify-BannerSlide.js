// [FIX] Control nay duoc lazy-load qua AJAX SAU khi document.ready da chay
// => $(document).ready se KHONG init owl cho noi dung tai bang AJAX (banner hien 1 anh to, khong thanh dai logo).
// Doi sang ajaxComplete + guard .not('.owl-loaded') de init dung sau moi lan AJAX (giong tin-slide).
function _initBannerSlideOwl() {
    $(".owl-carousel").not(".owl-loaded").owlCarousel({
        loop: true, margin: 5, autoplay: true, autoplayTimeout: 5000, autopplaySpeed: 1000,
        smartSpeed: 500, autoplayHoverPause: true, nav: true, center: false, mergeFit: true,
        lazyLoad: true, dots: false,
        navText: ['<i class="fas fa-chevron-left"></i>', "<i class='fas fa-chevron-right'></i>"],
        responsive: { 0: { items: 2 }, 600: { items: 3 }, 1000: { items: 5 } }
    });
}
$(document).ready(function () { _initBannerSlideOwl(); });
$(document).ajaxComplete(function () { _initBannerSlideOwl(); });
