var _window = $(window), _scrollLock = true;
$(document).ready(function () {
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
                var ChangePrice = Number($("#ChangePrice").html().replace(",",""));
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
        success: function(data) {            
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
    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        data: { fromCurrency: Currecy, Amount: $("#hdnNAmount").val(), ToCurrency: $(input).val() }, //input parameters to action
        success: function (data) {
            var ChangePrice = numberWithCommas(Number(data.Amount));
           // $("#hdnNAmount").val(ChangePrice)
            $("#spnAmount").html(ChangePrice)             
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
$(document).ready(function(){
    $(".video-link").click(function(){
        //as noted in addendum, check for querystring exitence
        var symbol = $("#video")[0].src.indexOf("?") > -1 ? "&" : "?";
        //modify source to autoplay and start video
        $("#video")[0].src += symbol + "autoplay=1";
    });
    $( ".video-modal .modal-header .close" ).click(function() {
        $('#video').attr('src', 'https://www.youtube.com/embed/cMCKiVQ-z2I');
    });

// add this querry for play and pouse USP video 

// smooth scroll and active nav on course detail page 

    $('.nav-item[href^="#"]').on('click',function (e) {
        // e.preventDefault();
        
        var target = this.hash,
        $target = $(target);
        $('.nav-item').removeClass('active');
        $(this).addClass('active');
    $('html, body').stop().animate({
        'scrollTop': $target.offset().top-70
        }, 900, 'swing', function () {
        window.location.hash = target;
        });
    });


    $(window).scroll(function() {    
        var scroll = $(window).scrollTop();

        //>=, not <=
        if (scroll >= 500) {
            //clearHeader, not clearheader - caps H
            $(".scroll-nav").addClass("fixed-sroll-nav");
        }else{
            $(".scroll-nav").removeClass("fixed-sroll-nav");
        }
    }); //missing );
    // smooth scroll and active nav on course detail page
});   