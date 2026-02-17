function OneOnOnBuyNow(Country, cType, TType) {
    
    var new_Duration1 = 0;
    
    if ($("input[name=OneOnOne]:checked").val() == 1) {
        new_Duration1 = (Number(_Duration) * 2);

    } else {
        new_Duration1 = Number(_Duration);
    }
    
    var ddarr = SelectedDate.sort(function (o) { return o });
    SelectedDate = ddarr;
    ddarr1= SelectedDate.sort(function (a, b) {
        var c = new Date(a);
        var d = new Date(b);
        return c - d;
    });
    SelectedDate = ddarr1;
    
   
    if (new_Duration1 == SelectedDate.length)
    {
        _SelectedDate = SelectedDate[0];
        let Price = "";
        var IsCurr = false;
        if (typeof ($("#OneCurrencyId").val()) != "undefined") {
            if ($("#OneCurrencyId").val() == $("#_CurrencyId").val()) {
                IsCurr = false;
            } else {
                IsCurr = true;
            }
        } else {
            IsCurr = false;
        }
        if (typeof ($("#spnAmount").html()) != "undefined") {
            Price = $("#spnAmount").html();
        }
        var url = OneOnOneBuyNow_Url;
        url = url.replace("indiaa", Country.replace(/ /g, "_"));
        url = url.replace("typeCC", cType);
        url = url.replace("TType", TType);
        url = url.replace("AmountVal", Price);
        url = url.replace(/&amp;/g, "&");
        url = url.replace("ChangeCurrencyVal", $("#OneCurrencyId").val());
        url = url.replace("IsChangeCurrencyVal", IsCurr);
        //alert(url);
        $("#dialog-edit-vender").html("");
        $("#dialog-edit-vender").dialog({
            //title: 'Buy Now',
            title: '',
            autoOpen: false,
            resizable: true,
            height: 625,
            width: 600,
            top: 300,
            //show: { effect: 'drop', direction: "up" },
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
                            var _DateType = $("input[name=OneOnOne]:checked").val()
                            $("#DateRange").val(_SelectedDate);
                            $("#DateType").val(_DateType);
                            
                            fn_1_On_1_GetWeekDate(_SelectedDate);
                            //fnGetDatetype_Slider();
                            fn_1_On_1_GetDatetype();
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
        //bootbox.alert("Please select respective  date");
        bootbox.alert("You have selected " + SelectedDate.length + " days, you can select upto " + new_Duration1+" days.");        
        $(".bootbox-accept").html("Go Back");
    }
}
function OneOnOnBuyNow_1(cType, TType) {

    Country = _Country;
    var new_Duration1 = 0;    
    if ($("input[name=OneOnOne]:checked").val() == 1) {
        new_Duration1 = (Number(_Duration) * 2);

    } else {
        new_Duration1 = Number(_Duration);
    }

    var ddarr = SelectedDate.sort(function (o) { return o });
    SelectedDate = ddarr;
    //var sss= SelectedDate.sort(function (a, b) {
    //     var c = new Date(a);
    //     var d = new Date(b);
    //     return c - d;
    // });


    
    if (new_Duration1 == SelectedDate.length) {
        _SelectedDate = SelectedDate[0];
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
        if (typeof ($("#ChangePrice_One_One").val()) != "undefined") {
            Price = $("#ChangePrice_One_One").html();
        }
        var url = OneOnOneBuyNow_Url;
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
            height: 625,
            width: 600,
            top: 300,
            //show: { effect: 'drop', direction: "up" },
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
                            $("#DateRange").val(_SelectedDate);
                            fn_1_On_1_GetWeekDate(_SelectedDate);
                            //fnGetDatetype_Slider();
                            fn_1_On_1_GetDatetype();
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
        bootbox.alert("Please select respective  date");
    }
}
function fn_1_On_1_GetDatetype() {


    if ($("#ZoneId").val() == "") {
        bootbox.alert("Please select time zone.")
        return false;
    }

    let Strval = "";
    let StrvalSpan = "";
    let fromTime = $(".slider-time").html();
    fromTime = fromTime.replace(/ /g, "").toLocaleLowerCase();
    var ToTime;
    let _Duration = $("#Duration").val();
    if ($("input[name=OneOnOne]:checked").val() == 1) {
         ToTime = _ToTime(4);
        //_Duration = _Duration * 2;
        //Strval = "<b>" + $("#DateRange").val() + "</b>" + " " + fromTime + " To " + ToTime + " " + $("#ZoneId option:selected").text();

        //// StrvalSpan = "Date: " + Strval;

        //if ($("input[name=TrainingWeekDateType]:checked").val() == 1) {
        //    for (var i = 0; i < _Duration; i++) {
        //        var _date = fn_1_On_1_AddDate(i);
        //        StrvalSpan += "<br/><span>Date: <b>" + _date + "</b>" + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
        //    }
        //} else {
        //    for (var i = 0; i < _Duration; i++) {
        //        var _date = AddWeekEndDate(i);
        //        StrvalSpan += "<br/><span>Date: <b>" + _date + "</b>" + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
        //    }
        //}



    }
    if ($("input[name=OneOnOne]:checked").val() == 2) {

         ToTime = _ToTime(8);
        //Strval = "<b>" + $("#DateRange").val() + "</b>" + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text();
        //if ($("input[name=TrainingWeekDateType]:checked").val() == 1) {
        //    for (var i = 0; i < _Duration; i++) {
        //        var _date = fn_1_On_1_AddDate(i);
        //        StrvalSpan += "<br/><span>Date: <b>" + _date + "</b>" + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
        //    }
        //} else {
        //    for (var i = 0; i < _Duration; i++) {
        //        var _date = AddWeekEndDate(i);
        //        StrvalSpan += "<br/><span>Date: <b>" + _date + "</b> " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
        //    }
        //}
    }

    StrvalSpan = "";
    for (var i = 0; i < SelectedDate.length; i++) {
        var d1 = getFormattedDate_2(SelectedDate[i]);
        StrvalSpan += "<br/><span>Date: <b>" + d1 + "</b> " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
    }

    if (typeof ($("input[name=OneOnOne]:checked").val()) != "undefined" && $("#DateRange").val() != "") {
        $("#_Sheduleid").show();
    }
    $("#spnTime").html(StrvalSpan);
    $("#TrainingSheduleDate").val(StrvalSpan);
}

function getFormattedDate_2(date) {
    date = new Date(date);    
    let year = date.getFullYear().toString().substr(-2);
    var m = (1 + date.getMonth()).toString();
    var d = date.getDate().toString();
    let month = ("0" + m).slice(-2);
    let day = ("0" + d).slice(-2);
    month = date.toLocaleString('default', { month: 'short' })
    //return month + '/' + day + '/' + year;
    return day + '-' + month + '-' + year;
}

function fn_1_On_1_GetWeekDate(date) {
    date = new Date(date)
    $("#_DateRange").val(getFormattedDate(date))
}
function fn_1_On_1_AddDate(IncVal) {
    IncVal = IncVal == 0 ? 0 : 1;
    let date = new Date($("#_DateRange").val());
    date = date.setDate(date.getDate() + IncVal);
    date = new Date(date);
    var dd = getFormattedDate(date);
    $("#_DateRange").val(dd)
    return dd;
}
function fn_1_On_1_Date_Add(date, IncVal) {    
    IncVal = IncVal == 0 ? 0 : 1;
    let newdate = new Date(date);    
    newdate = newdate.setDate(newdate.getDate() + IncVal);
    newdate = new Date(newdate);
    var _day = newdate.getDay();
    if (_day == 0) {
        newdate = newdate.setDate(newdate.getDate() + 1);
        newdate = new Date(newdate);
    }
    if (_day == 6) {
        newdate = newdate.setDate(newdate.getDate() + 2);
        newdate = new Date(newdate);
    }
    var dd = getFormattedDate(newdate);
    return dd;
}
function fn_1_On_1_GetDatetype_Slider() {

    fn_1_On_1_GetWeekDate($("#DateRange").val());
    fn_1_On_1_GetDatetype();
}
function fn_1_On_1_GetDatetype_2() {

    fn_1_On_1_GetWeekDate($("#DateRange").val());
    fn_1_On_1_GetDatetype();
}
function fn_1_On_1_GetDatetype_8() {
    
    fn_1_On_1_GetWeekDate($("#DateRange").val());
    fn_1_On_1_GetDatetype();
}
function fn_1_On_1_AddWeekEndDate(_date, IncVal) {
    
    IncVal = IncVal == 0 ? 0 : 1;
    let date = new Date(_date);
    date = date.setDate(date.getDate() + IncVal);

    date = new Date(date);
    var _day = date.getDay();
    
    if (_day == 1) {
        date = date.setDate(date.getDate() + 5);
        date = new Date(date);
    }
    if (_day == 2) {
        date = date.setDate(date.getDate() + 4);
        date = new Date(date);
    }
    if (_day == 3) {
        date = date.setDate(date.getDate() + 3);
        date = new Date(date);
    }
    if (_day == 4) {
        date = date.setDate(date.getDate() + 2);
        date = new Date(date);
    }
    if (_day == 5) {
        date = date.setDate(date.getDate() + 1);
        date = new Date(date);
    }

    var dd = getFormattedDate(date);
    //$("#_DateRange").val(dd)
    return dd;
    //  return getFormattedDate(date);
}
function clrDate() {
    SelectedDate = [];
    _SelectedDate = "";
    $(".Selected_Date").addClass("event")
    $(".event").removeClass("Selected_Date")
    $(".event").attr("title", "Available")
    $("input[name=OneOnOneWeekDayWeekEnd]").prop("checked", false)
    

}
function clrDate1() {
    
    SelectedDate = [];
    _SelectedDate = "";
    $(".Selected_Date").addClass("event")
    $(".event").removeClass("Selected_Date")
    $(".event").attr("title", "Available")
    $("input[name=OneOnOneWeekDayWeekEnd]").prop("checked", false)
    $("input[name=OneOnOne]").prop("checked", false)


}
function clrDate2() {
    SelectedDate = [];
    _SelectedDate = "";
    $(".Selected_Date").addClass("event")
    $(".event").removeClass("Selected_Date")
    $(".event").attr("title", "Available")
    $("input[name=rdoGroupTraining]").prop("checked", false)


}

function GroupTrainingBuyNow() {
    //'co','ILO'
    if ($("input[name='rdoGroupTraining']").is(":checked")) {
        
        var GroupTrainingdate = $("input[name='rdoGroupTraining']:checked").val();
        var asignId = $("input[name='rdoGroupTraining']:checked").attr("asign");
        let Price = "";
        var IsCurr = false;
        if (typeof ($("#GCurrencyId").val()) != "undefined") {
            if ($("#GCurrencyId").val() == $("#_CurrencyId").val()) {
                IsCurr = false;
            } else {
                IsCurr = true;
            }
        } else {
            IsCurr = false;
        }
        if (typeof ($("#GCurrencyId").val()) != "undefined") {
            Price = $("#spngtPrice").html();
        }
        var url = GroupTrainigBuyNow_Url;
        url = url.replace("indiaa", _Country);
        url = url.replace("typeCC", 'co');
        url = url.replace("TType", 'ILO');
        url = url.replace("AmountVal", Price);
        url = url.replace(/&amp;/g, "&");
        url = url.replace("ChangeCurrencyVal", $("#GCurrencyId").val());
        url = url.replace("IsChangeCurrencyVal", IsCurr);        
        $("#dialog-edit-vender").html("");
        $("#dialog-edit-vender").dialog({
            
            title: 'Group Training',
            autoOpen: false,
            resizable: true,
            height: 625,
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
                                StrvalSpan += "<br/><span>Date: <b>" + _GroupTrainingdate + "</b> " + _GroupTrainingTime.split('-')[0] + " to " + _GroupTrainingTime.split('-')[1] +"</span>";
                            }

                            $("#lblGTDateRange").html(StrvalSpan);
                            $("#DateRange").val(StrvalSpan);
                            $("#VendorName").val(_VendorName);
                            if (asignId == 0) {
                                $("#divpayment").hide();
                            }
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
        bootbox.alert("Please select respective  date");
    }
}

function bookNow() {
    
    if ($("input[name='rdoGroupTraining']").is(":checked")) {
        //'india','co','ILO'
        GroupTrainingBuyNow();
    } else if ($("input[name='OneOnOne']").is(":checked")) {
        //'india','co','ILO'
        OneOnOnBuyNow(_Country, 'co', 'ILO')
    }
}


//-----------------------------New changes--------------------------------
$(function () {
    var dt = new Date();
    $("#myRange").val(9 * 60);
    var val = $("#myRange").val();
    $('.slider-time').html(TimeFormat(val));
    $("#Time").val($('.slider-time').html());
    $("#myRange").change(function () {
        $("#rangeTime").val(this.value);
        $('.slider-time').html(TimeFormat(this.value));
        var time = $('.slider-time').html();
        $("#Time").val(time);
        fnGetDatetype_Slider_New();

    });
})

$(function () {
    var today = new Date();
    var tomorrow = new Date();
    tomorrow.setDate(today.getDate() + 1);
    debugger;
    $("#datepicker_t").datepicker({
        minDate: tomorrow,
        beforeShow: function (input, inst) {
            var $input = $(input);
            var $modal = $input.closest('.modal-dialog');
            // Ensure the datepicker is positioned correctly
            inst.dpDiv.css({
                top: $input.offset().top - $modal.offset().top + $input.outerHeight(),
                left: $input.offset().left - $modal.offset().left
            });
        },
        //autoclose: true,
        altField: $(this).focus(),
        onSelect: function (dateText, inst) {
            if ($("input[name=OneOnOne]").is(":checked")) {
                if ($("input[name=OneOnOneWeekDayWeekEnd]").is(":checked")) {
                    
                    GetWeekDate_New(dateText)
                    fnGetDatetype_new();


                } else {
                    bootbox.alert("Please select week days/week end.")
                    $("#datepicker_t").val("");
                    return false;
                }
            } else {
                bootbox.alert("Please select Hours.")
                $("#datepicker_t").val("");
                return false;
            }


        }
    });
})

//------------------------------------------------------------------------
