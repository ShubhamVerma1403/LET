
$('#customers-testimonials-flexi').owlCarousel({
    loop: true,
    center: true,
    items: 3,
    margin: 20,
    autoplay: true,
    dots: true,
    autoplayTimeout: 10000,
    smartSpeed: 600,
    responsive: {
        0: {
            items: 1
        },
        600: {
            items: 3
        }
    }
});