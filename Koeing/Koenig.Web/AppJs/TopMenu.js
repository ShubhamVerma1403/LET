$(document).ready(function () {

    $(".subm_1").click(function () {
        var hoverElem = this;
        $.ajax({
            type: "POST",
            url: '/Home/MParentMenu',
            data: {},
            success: function (data) {

                $(hoverElem).append(data);
            },
            error: function (data) {
                console.log(data);
            }
        });
    });


});
function fnGeLogin() {
    $.ajax({
        type: "POST",
        url: '/Account/GetLogin',
        data: {},
        success: function (data) {
            $("#_LoginModal").html(data);
        }
        , error: function (data) {
            console.log(data);
        }
    });
}
function fnGetMobileCookie() {

    $.ajax({
        type: "POST",
        url: '/Course/GetCookieMobile',
        data: {},
        success: function (data) {
            $("#_CookieModal").html(data);
        }
        , error: function (data) {
            console.log(data)

        }
    });
}
function fnGetMobileDesktop() {

    $.ajax({
        type: "POST",
        url: '/Course/GetCookieDesktop',
        data: {},
        success: function (data) {

            if (data.Count == 0) {
                bootbox.alert("This is your first visit");
            } else {
                $("#myDropdown").html(data.HTMLString);
                document.getElementById("myDropdown").classList.toggle("show");
            }

        }
        , error: function (data) {
            console.log(data)

        }
    });
}