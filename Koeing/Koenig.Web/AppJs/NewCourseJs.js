$(document).ready(function() {
    $(".testimonials-carousel").owlCarousel({
        autoplay: true,
        dots: true,
        //nav: true,
        loop: true,
        items: 1
    });
});
$(document).ready(function() {
    $("#pagingDiv").on("click", "a", function() {
        // alert("Page: " + $(this).attr("pn"));
        e.preventDefault();
        var In = $(this).attr("pn");
        fnGetCourseList(In);
        var result = Paging($(this).attr("pn"), 5, TotalCount, "myClass", "myDisableClass");
        $("#pagingDiv").html(result)
    });
    $("#book-now").click(function() {
        _openRequestTrialClass();
    });
});

window.onload = function() {    
    GetNewCourseList();
    fnGetFAQ();
}


function Paging(PageNumber, PageSize, TotalRecords, ClassName, DisableClassName) {
    var ReturnValue = "";

    var TotalPages = Math.ceil(TotalRecords / PageSize);
    if (+PageNumber > 1) {
        if (+PageNumber == 2)
            ReturnValue = ReturnValue + "<a pn='" + (+PageNumber - 1) + "' class='" + ClassName + "'>Previous</a>";
        else {
            ReturnValue = ReturnValue + "<a pn='";
            ReturnValue = ReturnValue + (+PageNumber - 1) + "' class='" + ClassName + "'>Previous</a>";
        }
    }
    else
        ReturnValue = ReturnValue + "<span class='" + DisableClassName + "'>Previous</span>";
    if ((+PageNumber - 3) > 1)
        ReturnValue = ReturnValue + "<a pn='1' class='" + ClassName + "'>1</a>";
    /*&nbsp;.....&nbsp;|&nbsp;*/
    for (var i = +PageNumber - 3; i <= +PageNumber; i++)
        if (i >= 1) {
            if (+PageNumber != i) {
                ReturnValue = ReturnValue + "<a pn='";
                ReturnValue = ReturnValue + i + "' class='" + ClassName + "'>" + i + "</a>";
                /*&nbsp;|&nbsp;*/
            }
            else {
                ReturnValue = ReturnValue + "<span style='font-weight:bold;'>" + i + "</span>";
                /*&nbsp;|&nbsp;*/
            }
        }
    for (var i = +PageNumber + 1; i <= +PageNumber + 3; i++)
        if (i <= TotalPages) {
            if (+PageNumber != i) {
                ReturnValue = ReturnValue + "<a pn='";
                ReturnValue = ReturnValue + i + "' class='" + ClassName + "'>" + i + "</a>";
                /*&nbsp;|&nbsp;*/
            }
            else {
                ReturnValue = ReturnValue + "<span style='font-weight:bold;'>" + i + "</span>";
                /*&nbsp;|&nbsp;*/
            }
        }
    if ((+PageNumber + 3) < TotalPages) {
        ReturnValue = ReturnValue + "<a pn='"/*;.....& nbsp;*/
        ReturnValue = ReturnValue + TotalPages + "' class='" + ClassName + "'>" + TotalPages + "</a>";
    }
    if (+PageNumber < TotalPages) {
        ReturnValue = ReturnValue + "<a pn='";/*& nbsp;& nbsp;& nbsp;*/
        ReturnValue = ReturnValue + (+PageNumber + 1) + "' class='" + ClassName + "'>Next</a>";
    }
    else
        ReturnValue = ReturnValue + "<span class='" + DisableClassName + "'>Next</span>";/*& nbsp;& nbsp;& nbsp;*/

    return (ReturnValue);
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
    //url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("ChangeCurrencyVal", "INR");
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
        open: function(event, ui) {
            $(this).load(url);
        },
        close: function(event, ui) {
            $(this).dialog('close');
        }
    });

    var EmailIcon = 'Check Availability of Seat &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a>';
    $(".ui-dialog-title").html("");
    $(".ui-dialog-title").append(EmailIcon);

    $("#dialog-edit-vender").dialog('open');


    return false;
}

function openBuyNow(courseId, Country, cType, TType, Duration) {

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
    url = url.replace("StDuration", Duration);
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
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function(event, ui) {
            $(this).load(url);
        },
        close: function(event, ui) {
            $(this).dialog('close');
        }
    });
    $("#dialog-edit-vender").dialog('open');
    return false;

}
function _openRequestTrialClass() {
     
    var url = RequestOnlineDemo_url;
    url = url.replace(/&amp;/g, "&");
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        //title: 'Buy Now',
        title: '',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 700,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function(event, ui) {
            $(this).load(url);
        },
        close: function(event, ui) {
            $(this).dialog('close');
        }
    });
    $("#dialog-edit-vender").dialog('open');
    return false;

}


function GetNewCourseList() {
    $.ajax(
        {
            type: "POST",
            url: '/Course/GetCourseList',
            data: { Id: _CourseId, Date: $("#MonthYear").val(), Cuntry: _Country }, //input parameters to action
            beforeSend: function() {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#divCourseList').html(img);
            },
            success: function(data) {
                $("#divCourseList").html(data.HTMLString);
                _Currency = $('#CurrencyId').val();
                $('#CurrencyId').empty();
                $("#_CurrencyId").val(_Currency);
                $.each(data.Currency, function (i, item) {

                    $('#CurrencyId').append($('<option/>', {
                        value: item.Value,
                        text: item.Text
                    }));
                });
                $('#CurrencyId').val(_Currency);
            }
        });
}


function fnGetFAQ() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetCourseFAQ',
            data: { CourseId: _CourseId, Country: _Country }, //input parameters to action
            async: false,
            beforeSend: function() {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#_faqc').html(img);
            },
            success: function(data) {
                $('#_faqc').html(data.HTMLString);
                if (data.AllExamcode != "") {

                    $("#ExamCode").html(data.AllExamcode)
                }
            }
            , error: function(data) {
                console.log(data)

            }
        });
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
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function(event, ui) {
            $(this).load(url);
        },
        close: function(event, ui) {
            $(this).dialog('close');
        }
    });    
    $("#dialog-edit-vender").dialog('open');
    return false;

}


