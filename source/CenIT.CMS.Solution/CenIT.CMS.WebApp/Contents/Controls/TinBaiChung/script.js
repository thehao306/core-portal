$('.big-slider').slick({
    slidesToShow: 1,
    slidesToScroll: 1,
    autoplay: true,
    autoplaySpeed: 3000,
    speed: 600,

    arrows: true,
    dots: false,
    fade: false,

    prevArrow: `
        <button type="button" class="slick-prev">
            <i class="fas fa-chevron-left"></i>
        </button>
    `,
    nextArrow: `
        <button type="button" class="slick-next">
            <i class="fas fa-chevron-right"></i>
        </button>
    `
});
