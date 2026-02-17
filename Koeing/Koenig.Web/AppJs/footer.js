$(window).scroll(function () {
    if ($(this).scrollTop() > 100) {
        $('.back-to-top').fadeIn('slow');
    } else {
        $('.back-to-top').fadeOut('slow');
    }
});
$('.back-to-top').click(function () {
    $('html, body').animate({
        scrollTop: 0
    }, 1000, 'easeInOutExpo');
    return false;
});

$(document).ready(function () {

    var val = $("#LinkdenName").val();
    if ($("#LinkdenName").val() != "" && typeof val !== "undefined") {
        $("#btnEnquire").click();
    }
});