$(document).ready(function(){
  $('.banner-auto-slide-owl').owlCarousel({
    items: 1,  
    loop:true,
    margin:5,
    autoplay: true,
    autoplayTimeout:5000,
    autopplaySpeed: 1000,
    smartSpeed: 500,
    autoplayHoverPause: true,
    nav:true,
    center: false,
    mergeFit: true,
    lazyLoad: false,
    autoHeight: true,
    dots:false,
    mouseDrag: false,
    touchDrag: true,
    navText: ['<i class="fas fa-chevron-left"></i>',"<i class='fas fa-chevron-right'></i>"]
  })
});