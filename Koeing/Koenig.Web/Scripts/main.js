!(function (e) {    
    "use strict";
    if (e(".main-nav-m").length) {
        var o = e(".main-nav-m").clone().prop({ class: "mobile-nav d-lg-none" });
        e("body").append(o),
            e("body").prepend('<button type="button" class="mobile-nav-toggle d-lg-none"><i class="fa fa-bars"></i></button>'),
            e("body").append('<div class="mobile-nav-overly"></div>'),
            e(document).on("click", ".mobile-nav-toggle", function (o) {
                e("body").toggleClass("mobile-nav-active"), e(".mobile-nav-toggle i").toggleClass("fa-times fa-bars"), e(".mobile-nav-overly").toggle();
            }),
            e(document).on("click", ".mobile-nav .drop-down > a", function (o) {
                
                if (e(this).parent().hasClass("subm_1")) {
                    $.ajax({
                        type: "POST",
                        url: '/Home/MParentMenu',
                        data: {},
                        async: false,
                        success: function (data) {
                            $(".subm_1").append(data);
                        },
                        error: function (data) {
                            console.log(data);
                        }
                    });
                }
                if (e(this).parent().hasClass("hasChildnew_1")) {                    
                    var _Id = e(this).parent().attr("vendorid");
                    var hoverElem = e(this);                    
                    $.ajax({
                        type: "POST",
                        url: '/Home/MChildMenu',
                        data: { Id: _Id },
                        async: false,
                        success: function (data) {                           
                            hoverElem.parent().append(data);                            
                        },
                        error: function (data) {
                            console.log(data);
                        }
                    });
                }

                o.preventDefault(), e(this).next().slideToggle(400), e(this).parent().toggleClass("active");
            }),
            e(document).click(function (o) {
                var a = e(".mobile-nav, .mobile-nav-toggle");
                a.is(o.target) ||
                    0 !== a.has(o.target).length ||
                    (e("body").hasClass("mobile-nav-active") && (e("body").removeClass("mobile-nav-active"), e(".mobile-nav-toggle i").toggleClass("fa-times fa-bars"), e(".mobile-nav-overly").fadeOut()));
            });
    } else e(".mobile-nav, .mobile-nav-toggle").length && e(".mobile-nav, .mobile-nav-toggle").hide();
})(jQuery);
