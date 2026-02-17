
$(document).ready(function () {

    $("#book-now").click(function () {
        _openRequestTrialClass();
    });
});


function Paging(PageNumber, PageSize, TotalRecords, ClassName, DisableClassName) {

    PageSize = 6;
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

function IncreaseValue(input) {
    var num = $(input).parent().parent().parent().find("input[type=text]").val();
    var _num = Number(num) + 1;
    $(input).parent().parent().parent().find("input[type=text]").val(_num);
}
function DecreaseValue(input) {
    var num = $(input).parent().parent().parent().find("input[type=text]").val();
    if (Number(num) != 1) {
        var _num = Number(num) - 1;
        $(input).parent().parent().parent().find("input[type=text]").val(_num);
    }

}

$("#txtVCSearch").bind("propertychange change keyup paste input", function () {

    fnOnTextChangeGetCourseList(this)
});

function fnOnTextChangeGetCourseList(input1) {

    $.ajax(
        {
            type: "POST",
            url: '/Technology/GetNewCourseListFirstPageByText',
            data: { Id: $("#TechId").val(), Cuntry: _Country, SearchText: $(input1).val() }, //input parameters to action
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#loaderid').html(img);
            },
            success: function (data) {
                $("#loaderid").html("");
                $("#CourseListFirstPage").html("");
                $("#CourseListFirstPage").html(data);

            }
        });
}


function fnGetCourseListV1(Index) {
    $.ajax(
        {
            type: "POST",
            url: '/Technology/GetNewCourseListPageV1',
            data: { Id: $("#TechId").val(), PageIndex: Index, Cuntry: _Country, SearchText: $("#txtVCSearch").val() }, //input parameters to action
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#loaderid').html(img);
            },
            success: function (data) {
                $("#loaderid").html("");
                $("#divCourseList").html("");
                $("#divCourseList").html(data);
                _PageIndex = PageIndex;

            }
        });
}


function fnGetDateIncrement(Id1, Id2, Id3, Id4, Id5, Id6, I7) {

    if (Number($(Id1).val()) < 3) {
        var I = Number($(Id1).val()) + 1;
        $.ajax(
            {
                type: "POST",
                url: '/vendor/GetNewCourseDatePageV1',
                data: { CourseId: Id4, Day: I, Cuntry: _Country, Curency: Id5, Duration: Id6, Amount: I7 },
                success: function (data) {
                    if ($.trim(data.Month) != '') {
                        $(Id2).html(data.Month);
                        $(Id3).html(data.Date);
                    }
                    $(Id1).val(I);

                }
            });
    }
}

function fnGetDateDecrement(Id1, Id2, Id3, Id4, Id5, Id6, I7) {

    var I = Number($(Id1).val()) - 1;
    if (Number($(Id1).val()) > 0) {
        $.ajax(
            {
                type: "POST",
                url: '/vendor/GetNewCourseDatePageV1',
                data: { CourseId: Id4, Day: I, Cuntry: _Country, Curency: Id5, Duration: Id6, Amount: I7 },
                success: function (data) {
                    if ($.trim(data.Month) != '') {
                        $(Id2).html(data.Month);
                        $(Id3).html(data.Date);
                    }
                    $(Id1).val(I);

                }
            });
    }
}


function DateBookNow(Cid, _Curency, _Duration, _Amount, dateRange) {
    debugger;
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Book Now',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 500,
        top: 300,
        //show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            //$(this).load(url);
            var Div = $(this);
            $.ajax(
                {
                    type: 'POST',
                    url: "/vendor/VendordateBook",
                    data: { courseId: Cid, country: _Country, type: 'co', TrainingType: '', Curency: _Curency, Duration: _Duration, Amount: _Amount, DateRange: dateRange }, //input parameters to action
                    success: function (data) {
                        $(Div).html(data);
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

function fnByNow(courseId, Country, cType, TType, _Duration, Fee, Currency, Course, CourseContents, curl) {

    let Price = "";
    let duration = "";
    let CourseContent = Course + " Course Content " + CourseContents;
    duration = _Duration


    Price = Fee.replace("Online", "").replace(",", "").replace("₹", "").replace("E", "").replace(":", "").replace($("#CurrencyId").val(), "").trim();

    openBuyNow(courseId, Country, cType, TType, duration, Fee)

    //if (VendorId == 7) {
    //    openVendorPopupSchdule(courseId, Country, cType, TType, Price)
    //} else {
    //    if (Clist.indexOf(Country.toLowerCase()) == -1) {
    //        if (Clist.indexOf(Continent.toLowerCase()) == -1) {                
    //            openBuyNow(courseId, Country, cType, TType, duration, Fee)
    //            return false;
    //        }
    //    }
    //    if (Fee == "On Request") {
    //        openBuyNow(courseId, Country, cType, TType, duration, Fee)

    //    } else {
    //        if ((Clist.indexOf(Country.toLowerCase()) == -1 || Clist.indexOf(Continent.toLowerCase())) && cType == "co") {
    //            NewopenVendorPopupSchdule(courseId, Country, cType, "ILO", Price, duration, Course, curl, CourseContents, Currency)

    //        } else {
    //            openBuyNow(courseId, Country, cType, TType, duration, Fee)
    //        }
    //    }
    //}


}




function openBuyNow(courseId, Country, cType, TType, Duration, Fee) {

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
    url = url.replace("AmountVal", Fee);


    //alert(url);
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        title: 'Buy Now',
        //title: '',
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
    $("#dialog-edit-vender").dialog('open');
    return false;

}


function _openRequestTrialClass() {

    var url = RequestOnlineDemo_url;
    url = url.replace(/&amp;/g, "&");
    $("#dialog-edit-vender").html("");
    $("#dialog-edit-vender").dialog({
        //title: 'Buy Now',
        title: 'Request a Demo Class',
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
    $("#dialog-edit-vender").dialog('open');
    return false;

}

function GetCourse(input1, input, _Id, type) {
    if ($(input1).children().hasClass("fa-plus")) {
        $.ajax({
            url: '/Technology/GetNewCourse',
            type: "POST",
            data: { Id: _Id, Cuntry: _Country, Type: type }, //input parameters to action
        }).done(function (data) {
            $("#p" + input).html(data);
        });

    }
}

