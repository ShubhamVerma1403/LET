$(document).ready(function () {
    $(".f-date").click(function () {
        $(".flexible-date-tip").toggleClass("tooltip-f");
    });
});

function GetYoutubeView() {

    $.ajax({
        type: 'Get',
        url: '/Course/GetYoutubeView',
        data: {}, //input parameters to action
        async: true,
        beforeSend: function () {
            var img = '<img src="../img/ajax-loader.gif" />';
            $('#youtubevideo').html(img);
        },
        success: function (data) {
            $("#youtubevideo").html(data);

            $("iframe#video").attr("src", $("iframe#video").attr("src").replace("autoplay=0", "autoplay=1"));
        }
    });
}
$(document).ready(function () {
    //$(".video-link").click(function(){
    //    //as noted in addendum, check for querystring exitence
    //    var symbol = $("#video")[0].src.indexOf("?") > -1 ? "&" : "?";
    //    //modify source to autoplay and start video
    //    $("#video")[0].src += symbol + "autoplay=1";
    //});
    //$( ".video-modal .modal-header .close" ).click(function() {
    //    $('#video').attr('src', 'https://www.youtube.com/embed/cMCKiVQ-z2I');
    //});
    $(".video-modal .modal-header .close").click(function () {
        $('#video').attr('src', 'https://www.youtube.com/embed/cMCKiVQ-z2I');
    });
});