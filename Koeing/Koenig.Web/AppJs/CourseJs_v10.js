var countryList = ['bangladesh', 'bhutan', 'burma (myanmar)', 'burma', 'sri lanka', 'nepal', 'myanmar', 'india', 'australia']
var _window = $(window), _scrollLock = true;
var percentVal = 0;
$(document).ready(function () {
    $(".card-header").click(function () {
        
        var hasClass = $(this).find(".fa").prop('class').includes('fa-minus')
        $(".card-header").find(".fa").removeClass("fa-minus").addClass("fa-plus")
        if (hasClass) {
            $(this).find(".fa").removeClass("fa-minus").addClass("fa-plus");
        } else {
            $(this).find(".fa").removeClass("fa-plus").addClass("fa-minus");
        }


    })

    $(".GTR")
        .click(function () {
         
            var Id = $(this).attr("asign");
            $.ajax(
                {
                    type: 'POST',
                    url: '/course/GetGTRDate',
                    data: { AssignmentId: Id, country: _Country }, //input parameters to action
                    async: false,
                    success: function (data) {

                        bootbox.alert(data);
                    }
                    , error: function (data) {
                        console.log(data)

                    }
                });
        });

    $(".CoStudent")
        .click(function () {
            var Id = $(this).attr("asign");
            $.ajax(
                {
                    type: 'POST',
                    url: '/course/GetCostudent',
                    data: { Id: Id }, //input parameters to action
                    async: false,
                    success: function (data) {

                        bootbox.alert(data);
                    }
                    , error: function (data) {
                        console.log(data)

                    }
                });
        });

    if ($(".strikeacceptmerging")[0]) {
        $("#strikeacceptmerging").show();
    }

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
    //fnGetFAQ();
    checkReferrer();

    $(".video-link").each(function () {
        $(this).click(function () {

            var vdoUrl = $(this).attr("video-src"); //get video sample video src
            var vdohtml = $(this).attr("data-title"); //get video sample button text

            ////as noted in addendum, check for querystring exitence
            //var symbol = $("#video")[0].src.indexOf("?") > -1 ? "&" : "?";
            ////modify source to autoplay and start video
            $("#video-name").html(vdohtml); //set video sample button text
            $.ajax({
                type: 'Get',
                url: '/Comman/GetYoutubeView',
                data: { vurl: vdoUrl }, //input parameters to action
                async: true,
                success: function (data) {
                    $("#youtubevideo_flexi").html(data.replace('id="video"', 'id="video_felxi"'));//id="video"
                    $("iframe#video_felxi").attr("src", $("iframe#video_felxi").attr("src").replace("autoplay=0", "autoplay=1"));
                }
            });
            //$("#video").attr('src', vdoUrl) //set video sample video src
            //$("#video")[0].src += symbol + "autoplay=1"; //on click sample video
        });
    });
    //on click clear video src
    $('#myModal').on('hidden.bs.modal', function () {

        $('#video_felxi').attr('src', '');

    })
    //on click clear video src
    $('input[name="OneOnOneWeekDayWeekEnd"]').change(function () {
        OneOnOneWeekDayWeekEndClickTrack($(this).val())
    });
});

function CoursealertPopup() {
    bootbox.alert("As per various studies, spaced learning is said to be  more effective. Forgetting and re-learning aids memorization.");
}

function openVendorPopupSchdule(courseId, Country, cType, TType) {

    let Price = "";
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

    if (typeof ($("#_ChangePrice").val()) != "undefined") {
        Price = $("#_ChangePrice").val();
    }
    var url = ScheduleBookYourSet_Url;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace("AmountVal", Price);
    url = url.replace("VendorIdVal", _VendorId);
    url = url.replace(/&amp;/g, "&");


    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Check Availability of Seat',
        autoOpen: false,
        resizable: true,
        height: 500,
        width: 720,
        top: 400,
        // show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $(this).load(url);
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });

    //var EmailIcon = 'Check Availability of Seat &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a>';
    //$(".ui-dialog-title").html("");
    //$(".ui-dialog-title").append(EmailIcon);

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
        title: 'Request a Demo Class',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 700,
        top: 300,
        //show: { effect: 'drop', direction: "up" },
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
    //var EmailIcon = 'Request a Demo Class &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a> ';
    //$(".ui-dialog-title").html("");
    //$(".ui-dialog-title").append(EmailIcon);
    $("#dialog-edit-vender").dialog('open');
    return false;

}


function openBuyNow(courseId, Country, cType, TType) {

    let Price = "";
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
    if (typeof ($("#_ChangePrice").val()) != "undefined") {
        Price = $("#_ChangePrice").val();
    }
    var url = BuyNow_Url;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("AmountVal", Price);
    url = url.replace(/&amp;/g, "&");
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);



    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        //title: 'Buy Now',
        title: '',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 600,
        top: 300,
        //show: { effect: 'drop', direction: "up" },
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
        bootbox.alert("We acknowledge your request for a demo. We will contact you shortly (usually within 2 hours).");
        //window.location.href = Thankyou_Url;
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
            data: { CourseId: _CourseId, Country: _Country, Duration: _Duration }, //input parameters to action
            async: false,
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#_OnlineSchedule').html(img);
            },
            success: function (data) {

                // $('#div-result') -> div in the main view
                if (data.HTMLString != "") {
                    $('#_OnlineSchedule').html(data.HTMLString);
                } else {
                    $('#_OnlineSchedule').html("<div class='div_1 course-class'>On Request</div>");
                }

                $('#spTimeZone').html(data.TimeName);
                // $('#secoEvent').html(data.SEOCalendor);
                $.each(data.Currency, function (i, item) {

                    $('#CurrencyId').append($('<option/>', {
                        value: item.Value,
                        text: item.Text
                    }));
                });
                $('#CurrencyId').val(_Currency);

                GetUSDPriceCurrency(_Currency)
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

function fnNewGetOnlineSchedule() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetLogoTimeZone',

            data: { CourseId: _CourseId, Country: _Country, Duration: _Duration }, //input parameters to action
            async: false,
            //beforeSend: function() {
            //    var img = '<img src="../img/ajax-loader.gif" />';
            //    $('#_OnlineSchedule').html(img);
            //},
            success: function (data) {

                $('#spTimeZone').html(data.TimeName);

                if ($('.CurrencyId').length > 0) {
                    $.each(data.Currency, function (i, item) {
                        $('.CurrencyId').append($('<option/>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                    $('.CurrencyId').val($("#_CurrencyId").val());
                    $(".spnGCurrencyId").html($("#_CurrencyId").val());

                } else {
                    $.each(data.Currency, function (i, item) {
                        $('#CurrencyId').append($('<option/>', {
                            value: item.Value,
                            text: item.Text
                        }));
                    });
                    $('#CurrencyId').val($("#_CurrencyId").val());
                    $(".spnGCurrencyId").html($("#_CurrencyId").val());


                }
                GetUSDPriceCurrency(_Currency)

            },
            error: function (data) {
                console.log(data)
                $('#_OnlineSchedule').html("");
            }
        });
}

function numberWithCommas(x) {

    return x.toString().replace(/(\d)(?=(\d\d\d)+(?!\d))/g, "$1,");
    //return x.toString().replace(/\B(?<!\.\d*)(?=(\d{3})+(?!\d))/g, ",");
}

function fnGroupTrainingAssignmentModel() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetGroupTrainingAssignment',
            //data: { CourseId: _CourseId, Country: _Country, Price: _Price, MetaDescription: _MetaDescription, CourseName: _CourseNames }, //input parameters to action
            //data: { CourseId: _CourseId, Country: _Country, Price: _Price, Duration: _Duration }, //input parameters to action
            data: { CourseId: _CourseId, Country: _Country }, //input parameters to action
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

                GetUSDPriceCurrency(_Currency)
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
//
window.onload = function () {

    fnNewGetOnlineSchedule();
    if ($("#spngtPrice").length > 0) {
        var spngtPrice = $("#spngtPrice").html();
        $("#spngtPrice").html(numberWithCommas(spngtPrice))
        var spnAmount = $("#spnAmount").html();
        $("#spnAmount").html(numberWithCommas(spnAmount))
    }
    if ($("#ZoneOneOnOneId").length > 0) {
        fnGetTimeZone();
    }
}

function fnGetILTCourseFee() {
    GetILTCourseFee("#ILTTr");
    $("#spnIlt").show();
}

function fnGetFAQ() {
    if ($('#_faqc').length) {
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
    if ($('#div-Feedback').length) {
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

        fnGetCouserCertificatePrice();


        fnGetQubits42();
        $(".CurrencyId").val($("#_CurrencyId").val());
        _scrollLock = false;
    }
})

function fnGetButtomEnquery() {

    $.ajax(
        {
            type: 'POST',
            url: '/Course/GetButtomEnquery',
            data: { Country: _Country }, //input parameters to action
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

function OnNewEnqSuccess(res) {


    if (res.IsStatus) {
        bootbox.alert("We acknowledge your request for a demo. We will contact you shortly (usually within 2 hours).");
        NewEnqueryForm();

    } else {
        bootbox.alert(res.Message);
        $("#btnNewSub").show();
        $("#_btnNewSub").hide();

    }
}


function NewEnqueryForm() {

    $.ajax(
        {
            type: 'POST',
            url: '/Course/CourseEnqueryForm',
            data: { country: _Country, Name: "", Email: "" }, //input parameters to action
            async: false,
            beforeSend: function () {
                //var img = '<img src="../img/ajax-loader.gif" />';
                //$('#frmEnquery').html(img);
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#frmEnquery').html("");
                $('#frmEnquery').html(data);

            }
        });

}


function fnGetQubits42() {
    $.ajax(
        {
            url: '/Course/GetQubits42',
            data: { Cid: _CourseId }, //input parameters to action
            async: false,
            beforeSend: function () {
                $('#DivQubits42').show();
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#DivQubits42').html(img);
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#DivQubits42').html(data.HTMLString);
                $('#C_Name').html(_CourseNames);
            }
            , error: function (data) {
                console.log(data)

            }
        });
}

function GetILTCourseFee(htmlId) {

    var Cid = Number(_CourseId);
    var Cname = _Country;
    $.ajax(
        {
            type: 'POST',
            url: '/Course/GetILTCourseFee',
            data: { Id: Cid, Country: Cname }, //input parameters to action

            beforeSend: function () {

                var img = '<img src="../img/ajax-loader.gif" />';
                $(htmlId).html(img);
            },
            success: function (data) {
                $(htmlId).html(data);
            }
            , error: function (data) {
                console.log(data)

            }
        });
}

function GetILTFee(htmlId) {

    var Cid = Number(_CourseId);
    var Cname = _Country;
    $.ajax(
        {
            type: 'POST',
            url: '/Course/GetILTFee',
            data: { Id: Cid, Country: Cname }, //input parameters to action

            beforeSend: function () {

                var img = '<img src="../img/ajax-loader.gif" />';
                $(htmlId).html(img);
            },
            success: function (data) {
                $(htmlId).html(data);
            }
            , error: function (data) {
                console.log(data)

            }
        });
}


function openTrainerAvailble(TraineNsme, Date) {

    let Price = "";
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

    if (typeof ($("#ChangePrice_One_One").html()) != "undefined") {
        Price = $("#ChangePrice_One_One").html();
    }
    var url = TrainnerAvailable_Url;
    url = url.replace("indiaa", _Country);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace("AmountVal", Price);
    url = url.replace(/&amp;/g, "&");
    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: '1-On-1 Training',
        autoOpen: false,
        resizable: true,
        height: 500,
        width: 700,
        top: 400,
        // show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {

            // $(this).load(url);
            var Div = $(this);
            $.ajax(
                {
                    type: 'GET',
                    url: url,//'/Course/GetILTFee',
                    data: {}, //input parameters to action


                    success: function (data) {

                        var _convertedate = convert(Date);
                        $(Div).html(data);
                        $("#spnTrainerName").html(TraineNsme);
                        $("#TrainerName").val(TraineNsme);
                        $("#DateRange").val(_convertedate);
                    }
                    , error: function (data) {
                        console.log(data)

                    }
                });

        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });
    $("#dialog-edit-vender").dialog('open');


    return false;

}


function convert(str) {
    var date = new Date(str),
        mnth = ("0" + (date.getMonth() + 1)).slice(-2),
        day = ("0" + date.getDate()).slice(-2);
    return [date.getFullYear(), mnth, day].join("-");
}

function openGroupSchdule(Country, cType, TType) {
    let Price = "";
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

    if (typeof ($("#_ChangePrice").val()) != "undefined") {
        Price = $("#_ChangePrice").val();
    }
    var url = GroupBookYourSet_Url;

    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace("AmountVal", Price);
    url = url.replace(/&amp;/g, "&");


    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Group Training',
        autoOpen: false,
        resizable: true,
        height: 500,
        width: 720,
        top: 400,
        // show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $(this).load(url);
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });

    $("#dialog-edit-vender").dialog('open');


    return false;
}

function openTrainerAvailbleOneOnOne(TraineNsme, Date) {
    clrDate();
    let Price = "";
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

    if (typeof ($("#ChangePrice_One_One").html()) != "undefined") {
        Price = $("#ChangePrice_One_One").html();
    }
    var url = TrainnerAvailable_Url;
    url = url.replace("indiaa", _Country);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace("AmountVal", Price);
    url = url.replace(/&amp;/g, "&");
    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: '1-On-1 Training',
        autoOpen: false,
        resizable: true,
        height: 500,
        width: 700,
        top: 400,
        // show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {

            // $(this).load(url);
            var Div = $(this);
            $.ajax(
                {
                    type: 'GET',
                    url: url,//'/Course/GetILTFee',
                    data: {}, //input parameters to action


                    success: function (data) {

                        // var _convertedate = convert(Date);
                        $(Div).html(data);
                        //$("#spnTrainerName").html(TraineNsme);
                        //$("#TrainerName").val(TraineNsme);
                        //$("#DateRange").val(_convertedate);
                        //$("#DateRange").hide();
                        //$("#spnTrainerName").hide();
                        //$("#lbltrname").hide();

                        $("#Amount").val($("#_ChangePrice").val());


                    }
                    , error: function (data) {
                        console.log(data)

                    }
                });

        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });
    $("#dialog-edit-vender").dialog('open');


    return false;

}

function AddRemoveExamCost(input) {
    $.ajax({
        type: 'POST',
        url: '/Course/GetExamcostByCourseId',
        data: { CourseId: _CourseId, Country: _Country, Currency: $("#CurrencyId").val() }, //input parameters to action

        //beforeSend: function () {

        //    var img = '<img src="../img/ajax-loader.gif" />';
        //    $(htmlId).html(img);
        //},
        success: function (data) {

            if ($(input).text() == "Add Exam") {
                var ChangePrice = Number($("#ChangePrice").html().replace(",", ""));
                var _ChangePrice = ChangePrice + Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice + Number(data.ExamCost));
                $("#_ChangePrice").val(_ChangePrice);
                $("#ChangePrice").html(ChangePrice);
                $(input).text("Includes Exam");
            } else if ($(input).text() == "Includes Exam") {
                var ChangePrice = Number($("#ChangePrice").html().replace(",", ""));
                var _ChangePrice = ChangePrice - Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice - Number(data.ExamCost));
                $("#ChangePrice").html(ChangePrice);
                $("#_ChangePrice").val(_ChangePrice);
                $(input).text("Add Exam");
            }
        }
        , error: function (data) {
            console.log(data)

        }
    })
}


function GroupTrainingAddRemoveExamCost(input) {

    $.ajax({
        type: 'POST',
        url: '/Course/GetExamcostByCourseId',
        data: { CourseId: _CourseId, Country: _Country, Currency: $("#GCurrencyId").val() }, //input parameters to action
        success: function (data) {

            if ($(input).text() == "Add Exam") {
                var ChangePrice = Number($("#spngtPrice").html().replace(",", ""));
                var _ChangePrice = ChangePrice + Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice + Number(data.ExamCost));
                $("#spngtPrice").val(_ChangePrice);
                $("#spngtPrice").html(ChangePrice);
                $(input).text("Includes Exam");
            } else if ($(input).text() == "Includes Exam") {
                var ChangePrice = Number($("#spngtPrice").html().replace(",", ""));
                var _ChangePrice = ChangePrice - Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice - Number(data.ExamCost));
                $("#spngtPrice").html(ChangePrice);
                $("#spngtPrice").val(_ChangePrice);
                $(input).text("Add Exam");
            }
        }
        , error: function (data) {
            console.log(data)

        }
    })
}



function one_on_1TrainingAddRemoveExamCost(input) {
    $.ajax({
        type: 'POST',
        url: '/Course/GetExamcostByCourseId',
        data: { CourseId: _CourseId, Country: _Country, Currency: $("#OneCurrencyId").val() }, //input parameters to action

        //beforeSend: function () {

        //    var img = '<img src="../img/ajax-loader.gif" />';
        //    $(htmlId).html(img);
        //},
        success: function (data) {

            if ($(input).text() == "Add Exam") {
                var ChangePrice = Number($("#spnAmount").html().replace(",", ""));
                var _ChangePrice = ChangePrice + Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice + Number(data.ExamCost));
                $("#spnAmount").val(_ChangePrice);
                $("#spnAmount").html(ChangePrice);
                $(input).text("Includes Exam");
            } else if ($(input).text() == "Includes Exam") {
                var ChangePrice = Number($("#spnAmount").html().replace(",", ""));
                var _ChangePrice = ChangePrice - Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice - Number(data.ExamCost));
                $("#spnAmount").html(ChangePrice);
                $("#spnAmount").val(_ChangePrice);
                $(input).text("Add Exam");
            }
        }
        , error: function (data) {
            console.log(data)

        }
    })
}
function GetGConvertedPrice(input) {

    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        data: { fromCurrency: $("#_CurrencyId").val(), Amount: $("#hdGNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action

        success: function (data) {
            var ChangePrice = numberWithCommas(Number(data.Amount));
            $("#spngtPrice").html(ChangePrice)
            //if ($("#btnaddexamcostG").text() == "Includes Exam") {
            //    $("#btnaddexamcostG").text("Add Exam");
            //    $("#btnaddexamcostG").click();
            //}
        }
        , error: function (data) {
            console.log(data)

        }
    })
}
function GetNConvertedPrice(input) {

    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        data: { fromCurrency: $("#_CurrencyId").val(), Amount: $("#hdnNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action

        success: function (data) {
            var ChangePrice = numberWithCommas(Number(data.Amount));
            $("#spnAmount").html(ChangePrice)

            if ($("#s1").length > 0) {
                if ($("#_CurrencyId").val() == $(input).val()) {
                    $("#s1").show();
                } else {
                    $("#s1").hide();
                }
            }
            //if ($("#btnaddexamcostN").text() == "Includes Exam") {
            //    $("#btnaddexamcostN").text("Add Exam");
            //    $("#btnaddexamcostN").click();
            //}
        }
        , error: function (data) {
            console.log(data)

        }
    })
}

function GetGConvertedPrice_New(input) {

    var Currecy = "";
    if ($("#Show_domestic_or_international").val() == "Domestic") {
        Currecy = "INR";
    } else {
        Currecy = "USD";
    }


    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        data: { fromCurrency: Currecy, Amount: $("#hdGNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action
        success: function (data) {
            var ChangePrice = numberWithCommas(Number(data.Amount));
            $("#spngtPrice").html(ChangePrice)
            $("#spnAmount").html(ChangePrice)
            if ($("#s1").length > 0) {
                if ($("#_CurrencyId").val() == $(input).val()) {
                    $("#s1").show();
                } else {
                    $("#s1").hide();
                }
            }
        }
        , error: function (data) {
            console.log(data)

        }
    })
}


function GroupTrainingAddRemoveExamCost_new(input) {

    $.ajax({
        type: 'POST',
        url: '/Course/GetExamcostByCourseId',
        data: { CourseId: _CourseId, Country: _Country, Currency: $("#GCurrencyId").val() }, //input parameters to action
        success: function (data) {

            if ($(input).text() == "Add Exam") {
                var ChangePrice = Number($("#spngtPrice").html().replace(",", ""));
                var _ChangePrice = ChangePrice + Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice + Number(data.ExamCost));
                $("#spngtPrice").val(_ChangePrice);
                $("#spngtPrice").html(ChangePrice);
                $("#spnAmount").html(ChangePrice)
                $(input).text("Includes Exam");
            } else if ($(input).text() == "Includes Exam") {
                var ChangePrice = Number($("#spngtPrice").html().replace(",", ""));
                var _ChangePrice = ChangePrice - Number(data.ExamCost);
                ChangePrice = numberWithCommas(ChangePrice - Number(data.ExamCost));
                $("#spngtPrice").html(ChangePrice);
                $("#spngtPrice").val(_ChangePrice);
                $("#spnAmount").html(ChangePrice)
                $(input).text("Add Exam");
            }
        }
        , error: function (data) {
            console.log(data)

        }
    })
}



function GetGConvertedPrice_New_1(input) {

    var Currecy = "";
    if ($("#Show_domestic_or_international").val() == "Domestic") {
        Currecy = "INR";
    } else {
        Currecy = "USD";
    }


    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        data: { fromCurrency: Currecy, Amount: $("#hdGNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action
        success: function (data) {
            var ChangePrice = numberWithCommas(Number(data.Amount));
            $("#spngtPrice").html(ChangePrice)
            //$("#spnAmount").html(ChangePrice)

        }
        , error: function (data) {
            console.log(data)

        }
    })
}



function GetGConvertedPrice_New_2(input) {

    var Currecy = "";
    if ($("#Show_domestic_or_international").val() == "Domestic") {
        Currecy = "INR";
    } else {
        Currecy = "USD";
    }

    let _amount = $("#hdnNAmount").val()
    if ($("#hdnPublicPrivate").val() == "IsPublic") {
        _amount = $("#hdnNAmount").val();
    } else {
        _amount = 2 * Number($("#hdGNAmount").val());
        if (_amount < Number($("#hdnNAmount").val())) {
            _amount = $("#hdnNAmount").val()
        }
    }
    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        /*data: { fromCurrency: Currecy, Amount: $("#hdnNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action*/
        data: { fromCurrency: Currecy, Amount: _amount, ToCurrency: $(input).val() }, //input parameters to action
        success: function (data) {
            var isTrueSet = ($("#_IsSurcharge").val() === 'true');
            if (isTrueSet) {
                percentVal = (Number(data.Amount) * 20 / 100);
                var ChangePrice = numberWithCommas(percentVal + Number(data.Amount));
                $("#spnAmount").html(ChangePrice)
            } else {
                var ChangePrice = numberWithCommas(Number(data.Amount));
                $("#spnAmount").html(ChangePrice)
            }

        }
        , error: function (data) {
            console.log(data)

        }
    })

    _amount = $("#hdnUCAmount").val()
    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        /*data: { fromCurrency: Currecy, Amount: $("#hdnNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action*/
        data: { fromCurrency: Currecy, Amount: _amount, ToCurrency: $(input).val() }, //input parameters to action
        success: function (data) {
            var ChangePrice = numberWithCommas(Number(data.Amount));
            $("#spnUCAmount").html(ChangePrice)

        }
        , error: function (data) {
            console.log(data)

        }
    })

}


//$(document).ready(function () {
//    checkReferrer();
//})
function checkReferrer() {
    var ref = document.referrer;
    $.ajax({
        type: 'Get',
        url: '/Home/ReferrerUrl',
        data: { Url: ref }, //input parameters to action
        async: true,
        success: function (data) {


        }
    });
}




$('#tag').change(function () {
    if ($(this).val().length >= 2) {
        $('#refresh').submit();
    }
});


function toggleTag(input) {

    if ($(input).find("i").hasClass('fa-caret-down')) {
        $(input).find(".fa").addClass("fa-caret-up").removeClass("fa-caret-down");
    } else {
        $(input).find(".fa").addClass("fa-caret-down").removeClass("fa-caret-up");
    }
}

function WebRegForm(input) {

    $.ajax(
        {
            type: 'POST',
            url: '/home/WebRegForm',
            data: { country: _Country, WebId: input }, //input parameters to action
            async: false,
            beforeSend: function () {

            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#_webinorRegistraion').html("");
                $('#_webinorRegistraion').html(data);

            }
        });

}

function OnWebBegin() {
    $("#btnsubmit").hide();
    $("#_btnNewSub").show();
}
function OnWebSuccess(res) {

    if (res.IsStatus) {
        window.location.href = '/Home/Thankyou';
    } else {
        bootbox.alert(res.Message);
        $("#btnsubmit").show();
        $("#_btnNewSub").hide();

    }
}
// add this querry for play and pouse USP video 
$(document).ready(function () {
    //$(".video-link").click(function(){
    //    //as noted in addendum, check for querystring exitence
    //    var symbol = $("#video")[0].src.indexOf("?") > -1 ? "&" : "?";
    //    //modify source to autoplay and start video
    //    $("#video")[0].src += symbol + "autoplay=1";
    //});
    $(".video-modal .modal-header .close").click(function () {
        $('#video').attr('src', 'https://www.youtube.com/embed/cMCKiVQ-z2I');
    });
});
// add this querry for play and pouse USP video 
function GetYoutubeView() {

    $.ajax({
        type: 'Get',
        url: '/Course/GetYoutubeView',
        data: {}, //input parameters to action
        async: true,
        success: function (data) {
            $("#youtubevideo").html(data);

            $("iframe#video").attr("src", $("iframe#video").attr("src").replace("autoplay=0", "autoplay=1"));
        }
    });
}


$('input[type=radio][name=OneOnOneWeekDayWeekEnd]').change(function () {
    var _this = this;

    $("#_IsSurcharge").val(false);
    //var isTrueSet = ($("#_IsSurcharge").val() === 'true');
    //if ($(this).val() == 2) {
    //    if (!isTrueSet) {
    //        bootbox.confirm({
    //            message: "Weekend options has a surcharge of 20%",
    //            buttons: {
    //                cancel: {
    //                    label: 'NOT OK',
    //                    className: 'btn-secondary btn-default'
    //                },
    //                confirm: {
    //                    label: 'OK',
    //                    className: 'btn-primary position_btn'
    //                }
    //            },
    //            callback: function (confirmed) {
    //                if (!confirmed) {
    //                    $(_this).prop('checked', false);
    //                    $("input[name=OneOnOneWeekDayWeekEnd][value='1']").prop("checked", true);
    //                } else {

    //                    $("#_IsSurcharge").val(true);
    //                    var amt = $("#spnAmount").html().replace(",", "").trim();
    //                    if (percentVal == 0) {
    //                        percentVal = (Number(amt) * 20 / 100);
    //                    }
    //                    amt = Number(amt) + percentVal
    //                    $("#spnAmount").html(numberWithCommas(amt));


    //                }
    //            }
    //        });
    //    }
    //} else {

    //    if (isTrueSet) {
    //        var amt = $("#spnAmount").html().replace(",", "").trim();
    //        amt = Number(amt) - percentVal
    //        $("#spnAmount").html(numberWithCommas(amt));
    //        $("#_IsSurcharge").val(false);
    //    }
    //}
});




function fnAddClickCount(input) {

    $.ajax(
        {
            type: "POST",
            url: '/Comman/AddBannerClickCount',
            data: { Id: input }, //input parameters to action           
            success: function (data) {


            }
        });
}


function getUltraFastTrack(_CourseId, _CourseName, _VendorId, _Country, currency, amount, requestType) {
    $("#ultraFastRegistraion").hide();
    $("#bodyultraFastRegistraion").html("");
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/getUltraFastTrackEnquery',
            data: { CourseId: _CourseId, CourseName: _CourseName, VendorId: _VendorId, Country: _Country },
            success: function (data) {

                $("#bodyultraFastRegistraion").html(data);
                $("#ultraFastRegistraion").show();
                $("#Amount").val(amount);
                $("#Currency").val(currency);
                $("#RequestType").val(requestType);
                $("#VendorName").val(_VendorName);
            }
            , error: function (data) {
                console.log(data)
            }
        });
}



function getFeeOnRequestForm(_CourseId, _CourseName, _VendorId, _Country) {
    $("#FeeOnRequestRegistraion").hide();
    $("#bodyultraFastRegistraion").html("");
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/getFeeOnRequestEnquery',
            data: { CourseId: _CourseId, CourseName: _CourseName, VendorId: _VendorId, Country: _Country },
            success: function (data) {

                $("#bodyFeeOnRequestRegistraion").html(data);
                $("#FeeOnRequestRegistraion").show();
                $("#VendorName").val(_VendorName);
            }
            , error: function (data) {
                console.log(data)
            }
        });
}



function getDateOnRequestForm(_CourseId, _CourseName, _VendorId, _Country) {
    $("#DateOnrequestRegistraion").hide();
    $("#bodyDateOnrequestRegistraion").html("");
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/getDateOnRequestEnquery',
            data: { CourseId: _CourseId, CourseName: _CourseName, VendorId: _VendorId, Country: _Country },
            success: function (data) {

                $("#bodyDateOnrequestRegistraion").html(data);
                $("#DateOnrequestRegistraion").show();
                $("#VendorName").val(_VendorName);
            }
            , error: function (data) {
                console.log(data)
            }
        });
}

function toggleButton(input) {
    if ($(input).hasClass("fa-plus")) {
        $(input).removeClass("fa-plus")
        $(input).addClass("fa-minus")
    } else {

        $(input).removeClass("fa-minus")
        $(input).addClass("fa-plus")
    }
}


setTimeout(function () {

    if (_VendorId == 32) {
        //if (countryList.indexOf(_Country.toLowerCase()) == -1) {
        //    // bootbox.alert("This course we are not offering here.")
        //    $("#awsText").show();
        //}

        $.ajax(
            {
                type: 'POST',
                url: '/Comman/AllowAWS',
                data: { country: _Country },
                success: function (data) {

                    if (data) {

                        $("#awsText").show();
                        $("#awsText").children().append("This course we are not offering here.");
                    }
                }
                , error: function (data) {
                    console.log(data)
                }
            });
    }
}, 100)


function getILTFeeRequestForm(_CourseId, _CourseName, _VendorId, _Country) {
    //$("#ILTFeeOnRequestRegistraion").hide();
    //$("#bodyultraFastRegistraion").html("");
    //$.ajax(
    //    {
    //        type: 'POST',
    //        url: '/Comman/getILTFeeRequestEnquery',
    //        data: { CourseId: _CourseId, CourseName: _CourseName, VendorId: _VendorId, Country: _Country },
    //        success: function (data) {

    //            $("#bodyILTFeeOnRequestRegistraion").html(data);
    //            $("#ILTFeeOnRequestRegistraion").show();
    //        }
    //        , error: function (data) {
    //            console.log(data)
    //        }
    //    });


    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({

        title: 'Request Classroom Fee for ' + _CourseName,
        autoOpen: false,
        resizable: true,
        height: 520,
        width: 600,
        top: 300,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            var Div = $(this);
            debugger;
            $.ajax(
                {
                    type: 'POST',
                    url: '/Comman/getILTFeeRequestEnquery',
                    data: { CourseId: _CourseId, CourseName: _CourseName, VendorId: _VendorId, Country: _Country },
                    success: function (data) {
                        $(Div).html(data);
                        $("#VendorName").val(_VendorName);
                    }
                    , error: function (data) {
                        console.log(data)
                    }
                });
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });
    $("#dialog-edit-vender").dialog('open');
}

function SampleClickTrack() {
     
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/FAQClickTrack',
            data: { PageId: _CourseId, PageType: 'CourseSampleVideo', PageTypeId: 6, FAQId: _CourseId },
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}
function FAQClickTrack(input,inp) {
    
    var fid = $(input).parent().attr("id");
    var Q= $(input).text().trim();
    var Ans=$(input).parent().parent().children(':nth-child(2)').children().html().trim();
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/AutoFAQClickTrack',
            data: { PageId: _CourseId, PageType: 'Course', PageTypeId: 1, FAQId: fid, Question: Q, Answer: Ans, FAQType: inp},
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}

function FAQClickTrack_2(input) {

    var fid = $(input).parent().attr("id");
    //var Q = $(input).text().trim();
    //var Ans = $(input).parent().parent().children(':nth-child(2)').children().html().trim();
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/FAQClickTrack',
            data: { PageId: _CourseId, PageType: 'Course', PageTypeId: 1, FAQId: fid },
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}

function OneOnOneWeekDayWeekEndClickTrack(input) {

    $.ajax(
        {
            type: 'POST',
            url: '/Comman/FAQClickTrack',
            data: { PageId: _CourseId, PageType: 'OneOnOneWeekDayWeekEnd', PageTypeId: 7, FAQId: input },
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}
function bookNowEnquire() {
   

    if ($("input[name='rdoGroupTraining']").is(":checked")) {
        _GroupTrainingEnquire();
    } else if ($("input[name='OneOnOne']").is(":checked")) {
        _OneOnOnEnquire(_Country, 'co', 'ILO')
    } else {
        _GroupTrainingEnquire();
    }
}


function TrendingTechnologiesClickTrack(input) {

    $.ajax(
        {
            type: 'POST',
            url: '/Comman/FAQClickTrack',
            data: { PageId: _CourseId, PageType: 'Trending Technologies', PageTypeId: 4, FAQId: input },
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}

function _GroupTrainingEnquire() {
    //'co','ILO'
    if ($("input[name='rdoGroupTraining']").is(":checked")) {

        var GroupTrainingdate = $("input[name='rdoGroupTraining']:checked").val();

        var url = GroupTrainigEnquire;
        url = url.replace("indiaa", _Country);
        url = url.replace("typeCC", 'co');
        url = url.replace("TType", 'ILO');
        url = url.replace(/&amp;/g, "&");
        url = url.replace("ChangeCurrencyVal", $("#GCurrencyId").val());
        $("#dialog-edit-vender").html("");
        $("#dialog-edit-vender").dialog({

            title: 'Enquire Now',
            autoOpen: false,
            resizable: true,
            height: 500,
            width: 600,
            top: 300,
            show: { effect: 'drop', direction: "up" },
            modal: true,
            draggable: true,
            open: function (event, ui) {
                var Div = $(this);
                $.ajax(
                    {
                        type: 'GET',
                        url: url,//'/Course/GetILTFee',
                        data: {}, //input parameters to action
                        success: function (data) {
                            $(Div).html(data);

                            StrvalSpan = "";

                            var _GroupTrainingdate = GroupTrainingdate.split('_')[0];
                            var _GroupTrainingTime = GroupTrainingdate.split('_')[1];
                            var _GroupTrainingdate = _GroupTrainingdate.split(',');
                            for (var i = 0; i < _GroupTrainingdate.length; i++) {
                                //var d1 = getFormattedDate_2(_GroupTrainingdate[i]);
                                StrvalSpan += "<br/><span>Date: <b>" + _GroupTrainingdate + "</b> " + _GroupTrainingTime.split('-')[0] + " to " + _GroupTrainingTime.split('-')[1] + "</span>";
                            }

                            $("#lblGTDateRange").html(StrvalSpan);
                            $("#DateRange").val(StrvalSpan);
                            $("#VendorName").val(_VendorName);

                        }
                        , error: function (data) {
                            console.log(data)
                        }
                    });
            },
            close: function (event, ui) {
                $(this).dialog('close');
            }
        });
        $("#dialog-edit-vender").dialog('open');
        return false;
    } else {


        var GroupTrainingdate = $("input[name='rdoGroupTraining']:checked").val();

        var url = GroupTrainigEnquire;
        url = url.replace("indiaa", _Country);
        url = url.replace("typeCC", 'co');
        url = url.replace("TType", 'ILO');
        url = url.replace(/&amp;/g, "&");
        url = url.replace("ChangeCurrencyVal", $("#GCurrencyId").val());
        $("#dialog-edit-vender").html("");
        $("#dialog-edit-vender").dialog({

            title: 'Enquire Now',
            autoOpen: false,
            resizable: true,
            height: 500,
            width: 600,
            top: 300,
            show: { effect: 'drop', direction: "up" },
            modal: true,
            draggable: true,
            open: function (event, ui) {
                var Div = $(this);
                $.ajax(
                    {
                        type: 'GET',
                        url: url,//'/Course/GetILTFee',
                        data: {}, //input parameters to action
                        success: function (data) {
                            $(Div).html(data);

                            StrvalSpan = "";



                            $("#lblGTDateRange").html(StrvalSpan);
                            $("#DateRange").val(StrvalSpan);
                            $("#VendorName").val(_VendorName);

                        }
                        , error: function (data) {
                            console.log(data)
                        }
                    });
            },
            close: function (event, ui) {
                $(this).dialog('close');
            }
        });
        $("#dialog-edit-vender").dialog('open');
    }
}

function _OneOnOnEnquire(Country, cType, TType) {

    let _Currency = "";
    if ($("#datepicker_t").val().trim() == "") {
        _GroupTrainingEnquire();
        return false;
    }



    if (typeof ($("#OneCurrencyId").val()) != "undefined") {
        _Currency = $("#OneCurrencyId").val();
    } else if (typeof ($("#GCurrencyId").val()) != "undefined") {
        _Currency = $("#GCurrencyId").val();
    }


    var url = OneOnOneBuyNowEnquire_Url;
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace(/&amp;/g, "&");
    url = url.replace("ChangeCurrencyVal", _Currency);


    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({

        title: '',
        autoOpen: false,
        resizable: true,
        height: 500,
        width: 650,
        top: 300,

        modal: true,
        draggable: true,
        open: function (event, ui) {
            var Div = $(this);
            $.ajax(
                {
                    type: 'GET',
                    url: url,
                    data: {},
                    success: function (data) {
                        $(Div).html(data);
                        var _DateType = $("input[name=OneOnOne]:checked").val()
                        var _OneOnOneWeekDayWeekEnd = $("input[name=OneOnOneWeekDayWeekEnd]:checked").val()
                        $("#TrainingSheduleDate").val($("#spnTime").html());
                        $("#lblGTDateRange").html($("#spnTime").html());
                        $("#DateRange").val($("#datepicker_t").val());
                        $("#DateType").val(_DateType);
                        $("#TrainingWeekDateType").val(_OneOnOneWeekDayWeekEnd);
                        $("#IsSurcharge").val($("#_IsSurcharge").val());
                        $("#ISPublicPrivate").val($("#hdnPublicPrivate").val());
                        $("#VendorName").val(_VendorName);
                    }
                    , error: function (data) {
                        console.log(data)
                    }
                });
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });
    $("#dialog-edit-vender").dialog('open');
    return false;

}

setTimeout(
    function () {
        AzureWhatsappReference()
    }, 10000);

function AzureWhatsappReference() {
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/AzureWhatsappReference',
            data: { ReferenceNumber: referenceNumber },
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}


function getCourseFlexiEnquery(_CourseId, _CourseName, _Country) {
    debugger;
    $("#CourseFlexiEnquery").hide();
    $("#bodyCourseFlexiEnquery").html("");
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/CourseFlexiEnquery',
            data: { Cid: _CourseId, CName: _CourseName, Country: _Country },
            success: function (data) {

                $("#bodyCourseFlexiEnquery").html(data);
                $("#CourseFlexiEnquery").show();

            }
            , error: function (data) {
                console.log(data)
            }
        });
}
