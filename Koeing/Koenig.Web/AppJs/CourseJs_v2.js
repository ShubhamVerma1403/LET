var _window = $(window), _scrollLock = true;
    $(document).ready(function () {
        $.ajaxSetup({ cache: false });
        $("#btnReserve").click(function (e) {
            e.preventDefault();
                var url = BookYourUrl;//$(this).attr('href');
                $("#dialog-edit").dialog({
                    title: 'Reserve Your Seat!',
                autoOpen: false,
                    resizable: false,
                    height: 480,
                    width: 500,
                show: {effect: 'drop', direction: "up" },
                modal: true,
                draggable: true,
                open: function (event, ui) {
                    $(this).load(url);
                },
                    close: function (event, ui) {
                        $(this).dialog('close');
                }
          });
        $("#dialog-edit").dialog('open');
        return false;
    });
        $("#btnInstructorLed").click(function (e) {
            e.preventDefault();
            var url = BookYourUrl;//$(this).attr('href');
            $("#dialog-edit").dialog({
                title: 'Reserve Your Seat!',
                autoOpen: false,
                resizable: false,
                height: 580,
                width: 600,
                show: { effect: 'drop', direction: "up" },
                modal: true,
                draggable: true,
                open: function (event, ui) {
                    $(this).load(url);
                },
                close: function (event, ui) {
                    $(this).dialog('close');
                }
            });
            $("#dialog-edit").dialog('open');
            return false;
        });
       
});
function CoursealertPopup() {
    bootbox.alert("As per various studies, spaced learning is said to be  more effective. Forgetting and re-learning aids memorization.");
}

function openVendorPopupSchdule(courseId, Country, cType, TType) {


    var IsCurr = false;
    if (typeof ($("#CurrencyId").val()) != "undefined") {
        if ($("#CurrencyId").val() == $("#_CurrencyId").val()) {
            IsCurr = false;
        } else {
            IsCurr = true;
        }
    } else {
        IsCurr = false;
    }
    var url = ScheduleBookYourSet_Url;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace(/&amp;/g, "&");


    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Reserve Your Seat',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 720,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $(this).load(url);
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });

    var EmailIcon = 'Check Availability of Seat &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a>';
    $(".ui-dialog-title").html("");
    $(".ui-dialog-title").append(EmailIcon);

    $("#dialog-edit-vender").dialog('open');


    return false;
}

function openRequestTrialClass(courseId, Country, cType, TType) {
    var url = TrialClass_Url;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace(/&amp;/g, "&");

    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Request a Demo Class in ILO section',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 700,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $(this).load(url);
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });

    //  let  ContinentPhone = '<i class="fa fa-phone"></i><a href="tel:'+$("#hdndemoContinentPhone").val()+'">' +$("#hdndemoContinentPhone").val()+'</a>';
    var EmailIcon = 'Request a Demo Class &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a> ';
    $(".ui-dialog-title").html("");
    $(".ui-dialog-title").append(EmailIcon);
    $("#dialog-edit-vender").dialog('open');
    return false;

}


function openBuyNow(courseId, Country, cType, TType) {
    debugger;
    var IsCurr = false;
    if (typeof ($("#CurrencyId").val()) != "undefined") {
        if ($("#CurrencyId").val() == $("#_CurrencyId").val()) {
            IsCurr = false;
        } else {
            IsCurr = true;
        }
    } else {
        IsCurr = false;
    }
    var url = BuyNow_Url;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace(/&amp;/g, "&");
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);

    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Buy Now',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 600,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $(this).load(url);
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });

    
  //var EmailIcon = 'Buy Now &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a> ';
   // $(".ui-dialog-title").html("");
    //$(".ui-dialog-title").append(EmailIcon);
    $("#dialog-edit-vender").dialog('open');
    return false;

}


function OnSuccess(response) {
    window.location.href = response.PaymentUrl;
}
function validateForm() {
    $.validator.unobtrusive.parse('form');
}
function OnEnqSuccess(response) {
    if (response == true) {
        window.location.href = Thankyou_Url;
    }
}

function fnGetVenue(input) {

    $("#VenueDetail").dialog({
        title: 'Venue Detail',
        autoOpen: false,
        resizable: false,
        height: 250,
        width: 500,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $.ajax({
                url: Venue_Url,
                type: 'POST',
                data: { Id: input },
                success: function (data) {

                    $("#tblVenueDetail").html(data);


                },
                error: function (data) {
                    bootbox.alert(data.statusText);
                }
            });
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });
    $("#VenueDetail").dialog('open');
    return false;
}

function fnGetOnlineSchedule() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetOnlineSchedule',
            //data: { CourseId: _CourseId, Country: _Country, Price: _Price, MetaDescription: _MetaDescription, CourseName: _CourseNames }, //input parameters to action
            //data: { CourseId: _CourseId, Country: _Country, Price: _Price, Duration: _Duration }, //input parameters to action
            data: { CourseId: _CourseId, Country: _Country,Duration: _Duration }, //input parameters to action
            async: false,
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#_OnlineSchedule').html(img);
            },
            success: function (data) {

                // $('#div-result') -> div in the main view
                $('#_OnlineSchedule').html(data.HTMLString);
                $('#spTimeZone').html(data.TimeName);
                // $('#secoEvent').html(data.SEOCalendor);
                $.each(data.Currency, function (i, item) {

                    $('#CurrencyId').append($('<option/>', {
                        value: item.Value,
                        text: item.Text
                    }));
                });
                $('#CurrencyId').val(_Currency);
                $.each(data.calendorList, function (index, item) {

                    var el = document.createElement('script');
                    el.type = 'application/ld+json';
                    el.text = JSON.stringify({

                        "@context": "http://schema.org",
                        "@type": "EducationEvent",
                        "name": _CourseNames,
                        "description": _MetaDescription,
                        "performer": "Koenig Solutions",
                        "image": data.logoPath,
                        "eventStatus": "https://schema.org/EventScheduled",
                        "eventAttendanceMode": "https://schema.org/OnlineEventAttendanceMode",
                        "location":
                        {
                            "@type": "Place",
                            "name": "Koenig Campus B-39, Plot No. 70",
                            "address": {
                                "@type": "PostalAddress",
                                "name": "New Delhi,India"
                            }
                        },
                        "offers":
                        {
                            "@type": "AggregateOffer",
                            "lowPrice": _Price,
                            "url": "https://www.koenig-solutions.com/",
                            "availability": "http://schema.org/InStock",
                            "validFrom": item.StartDate,
                            "price": _Price,
                            "priceCurrency": _Currency
                        },
                        "startDate": item.StartDate,
                        "endDate": item.EndDate,
                        "url": "https://www.koenig-solutions.com/",
                        "duration": "",
                        "organizer": {
                            "@type": "Organization",
                            "name": "Koenig Solutions Pvt. Ltd.",
                            "url": "https://www.koenig-solutions.com/"
                        }
                    }
                    );
                    document.querySelector('head').appendChild(el);
                })
            },
            error: function (data) {
                console.log(data)
                $('#_OnlineSchedule').html("");
            }
        });
}

window.onload = function () {
    fnGetLogo();
    
}
function fnGetFAQ() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetCourseFAQ',
            data: { CourseId: _CourseId, Country: _Country }, //input parameters to action
            async: false,
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#_faqc').html(img);
            },
            success: function (data) {
                $('#_faqc').html(data.HTMLString);
                if (data.AllExamcode != "") {
                    $("#ExamCode").html(data.AllExamcode)
                }
            }
            , error: function (data) {
                console.log(data)

            }
        });
}

function fnGetCouserCertificatePrice() {

    if ($('#vCouserCertificatePrice').length) {
        $.ajax(
            {
                type: 'POST',
                url: '/course/GetCouserCertificatePrice',
                data: { CourseId: _CourseId }, //input parameters to action
                async: false,
                beforeSend: function () {
                    var img = '<img src="../img/ajax-loader.gif" />';
                    $('#vCouserCertificatePrice').html(img);
                },
                success: function (data) {
                    $('#vCouserCertificatePrice').html(data.HTMLString);
                }
            });
    }


}

function fnFeedback() {
    $.ajax(
        {
            url: '/Widget/Feedback',
            data: { CourseId: _CourseId, Type: 'Course', Country: _Country }, //input parameters to action
            async: false,
            beforeSend: function () {
                $('#div-Feedback').show();
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#div-Feedback').html(img);
            },
            success: function (data) {

                // $('#div-result') -> div in the main view

                $('#div-Feedback').html(data);
            }
            , error: function (data) {
                console.log(data)

            }
        });
}

function fnGetLogo() {
    $.ajax({
        type: "POST",
        url: '/Course/GetLogo',
        data: { Type: '3', Id: _CourseId }, //input parameters to action
        beforeSend: function () {
            var img = '<img src="../img/ajax-loader.gif" />';
            $('#div_logo').html(img);
        },
        success: function (data) {
            // $('#div-result') -> div in the main view
            $("#div_logo").html(data);
        }
        , error: function (data) {
            console.log(data)

        }
    });
}

_window.scroll(function (event) {
    if (_scrollLock) {
        fnGetOnlineSchedule();
        fnGetCouserCertificatePrice();
        fnGetButtomEnquery();
        fnFeedback();
        fnGetFAQ();
        _scrollLock = false;
    }
})

function fnGetButtomEnquery() {

    $.ajax(
        {
            type: 'POST',
            url: '/Course/GetButtomEnquery',
            // data: { }, //input parameters to action
            async: false,
            beforeSend: function () {
                $('#frmeeq').show();
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#frmeeq').html(img);
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#frmeeq').html(data.HTMLString);
            }
            , error: function (data) {
                console.log(data)

            }
        });
}
function myviewmorecourse() {
    var dots = document.getElementById("dots_dots");
    var moreText = document.getElementById("more_more");
    var btnText = document.getElementById("myBtn_myBtn");

    if (dots.style.display === "none") {
        //alert('hello');
        dots.style.display = "inline";
        //btnText.innerHTML = "Read more";
        btnText.value = "view more";
        moreText.style.display = "none";

    }
    else {
        // alert('hi');
        dots.style.display = "none";
        //btnText.innerHTML = "Read less";
        btnText.value = "view less";
        moreText.style.display = "inline";

    }
}