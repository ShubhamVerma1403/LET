$(document).ready(function () {

    $(".card-header").click(function () {

        var hasClass = $(this).find(".fa").prop('class').includes('fa-minus')
        $(".card-header").find(".fa").removeClass("fa-minus").addClass("fa-plus")
        if (hasClass) {
            $(this).find(".fa").removeClass("fa-minus").addClass("fa-plus");
        } else {
            $(this).find(".fa").removeClass("fa-plus").addClass("fa-minus");
        }

        //$(this).find(".fa").removeClass("fa-plus").addClass("fa-minus");
    })

    $(".video-link").each(function () {
        
        $(this).click(function () {
            var vdoUrl = $(this).attr("videoUrl"); //get video sample video src
            var vdohtml = $(this).attr("data-title"); //get video sample button text
            //var symbol = $("#video")[0].src.indexOf("?") > -1 ? "&" : "?";
            $("#video-name").html(vdohtml); //set video sample button text 
            $.ajax({
                type: 'Get',
                url: '/Comman/GetYoutubeView',
                data: { vurl: vdoUrl }, //input parameters to action
                async: true,
                success: function (data) {
                     
                    $("#youtubevideo").html(data);
                    
                    $("iframe#video").attr("src", $("iframe#video").attr("src").replace("autoplay=0", "autoplay=1"));
                }
            });
        });
    });
    //on click clear video src
    $('#myModal').on('hidden.bs.modal', function () {
        $('#video').attr('src', '');
    })
    //on click clear video src

    //  Scroll animation 
        $(window).scrollTop(0);
         $(window).scroll(function() {
            if ($(document).scrollTop() > 25) {
            $(".ew-content").addClass("fade-in");
            }
        });
        // @* Scroll animation *@
        $('#customers-testimonials-flexi').owlCarousel({
            loop: true,
            center: true,
            items: 3,
            margin: 20,
            autoplay: true,
            dots:true,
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
});