//$(function () {
//    $('input').on('keypress', function (e) {
//        if (e.which == 32) {
//            if ($(this).val().trim() == "") {
//                $(this).val("");
//                return false;
//            } else {
//                return true;
//            }
//        }
//    });
//});


function AddDate(IncVal) {   
    IncVal = IncVal == 0 ? 0 : 1;
    let date = new Date($("#_DateRange").val());
    date = date.setDate(date.getDate() + IncVal);
    date = new Date(date);
    var _day = date.getDay();
    if (_day == 0) {
        date = date.setDate(date.getDate() + 1);
        date = new Date(date);
    }
    if (_day == 6) {
        date = date.setDate(date.getDate() + 2);
        date = new Date(date);
    }

    var dd = getFormattedDate(date);
    $("#_DateRange").val(dd)
    dd = getFormattedDateBuy(date);
    return dd;
}

function AddWeekEndDate(IncVal) {

    IncVal = IncVal == 0 ? 0 : 1;
    let date = new Date($("#_DateRange").val());
    date = date.setDate(date.getDate() + IncVal);

    //let date = new Date($("#_DateRange").val());
    // date = date.setDate(date.getDate() + IncVal);
    date = new Date(date);
    var _day = date.getDay();
    //if (_day == 1 || _day == 2 || _day == 3 || _day == 4 || _day==5) {
    //     date = date.setDate(date.getDate() + 1);
    //     date = new Date(date);
    //}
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
    $("#_DateRange").val(dd)
    dd = getFormattedDateBuy(date);
    return dd;
    //  return getFormattedDate(date);
}

function getFormattedDate(date) {
    let year = date.getFullYear();
    var m = (1 + date.getMonth()).toString();
    var d = date.getDate().toString();
    let month = ("0" + m).slice(-2);
    let day = ("0" + d).slice(-2);    
    return month + '/' + day + '/' + year;;
}

function getFormattedDateBuy(date) {
    
    let year = date.getFullYear().toString().substr(-2);
    var m = (1 + date.getMonth()).toString();
    var d = date.getDate().toString();
    let month = ("0" + m).slice(-2);
    let day = ("0" + d).slice(-2);
   
   month = date.toLocaleString('default', { month: 'short' })
   return day + '-' + month + '-' + year;
}

function fnGetDatetype() {

    

    if ($("#ZoneId").val() == "") {
        bootbox.alert("Please select time zone.")
        return false;
    }

    let Strval = "";
    let StrvalSpan = "";
    let fromTime = $(".slider-time").html();
    fromTime = fromTime.replace(/ /g, "").toLocaleLowerCase();

    let _Duration = $("#Duration").val();
    if ($("input[name=DateType]:checked").val() == 1) {
        var ToTime = _ToTime(4);
        _Duration = _Duration * 2;
        Strval = $("#DateRange").val() + " " + fromTime + " To " + ToTime + " " + $("#ZoneId option:selected").text();

        // StrvalSpan = "Date: " + Strval;

        if ($("input[name=TrainingWeekDateType]:checked").val() == 1) {
            for (var i = 0; i < _Duration; i++) {
                var _date = AddDate(i);
                StrvalSpan += "<br/><span>Date: " + _date + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
            }
        } else {
            for (var i = 0; i < _Duration; i++) {
                var _date = AddWeekEndDate(i);
                StrvalSpan += "<br/><span>Date: " + _date + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
            }
        }



    }
    if ($("input[name=DateType]:checked").val() == 2) {

        var ToTime = _ToTime(8);
        Strval = $("#DateRange").val() + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text();
        //StrvalSpan = Strval;

        //  StrvalSpan = "Date: " + Strval;
        //for (var i = 1; i < _Duration; i++) {
        //     var _date = AddDate(i);
        //StrvalSpan+="<br/><span>Date: "+_date+ " " + $(".slider-time").html() + " To " + ToTime + " " + $("#ZoneId option:selected").text()+"</span>";
        //}

        if ($("input[name=TrainingWeekDateType]:checked").val() == 1) {
            for (var i = 0; i < _Duration; i++) {
                var _date = AddDate(i);
                StrvalSpan += "<br/><span>Date: " + _date + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
            }
        } else {
            for (var i = 0; i < _Duration; i++) {
                var _date = AddWeekEndDate(i);
                StrvalSpan += "<br/><span>Date: " + _date + " " + fromTime + " to " + ToTime + " " + $("#ZoneId option:selected").text() + "</span>";
            }
        }
    }
    if (typeof ($("input[name=DateType]:checked").val()) != "undefined" && $("#DateRange").val() != "") {
        $("#_Sheduleid").show();
    }
    $("#spnTime").html(StrvalSpan);
    //$("#TrainingSheduleDate").val(Strval);
    $("#TrainingSheduleDate").val(StrvalSpan);



}

function _ToTime(input) {
    
    var myDate = "";
    if ($(".slider-time").html() == "12:00 PM") {
        var _time = "23:59:59";
        myDate = new Date($("#DateRange").val() + " " + _time);
    } else {
        myDate = new Date($("#DateRange").val() + " " + $(".slider-time").html());
    }
   
    var result = new Date(myDate.setHours(myDate.getHours() + input));
    //var ampm = (result.getHours() >= 12) ? "PM" : "AM";
    var ampm = (result.getHours() >= 12) ? "pm" : "am";
    var hours = (result.getHours() >= 12) ? result.getHours() - 12 : result.getHours();
    //return zeroPad(hours, 2) + ':' + zeroPad(result.getMinutes(), 2) + ' ' + ampm;

    if (hours == 0) {
        hours = 12;
    }

    var mnt = result.getMinutes();

    if (mnt == 59) {
        mnt = 0;
        hours = hours + 1;
    }

    //return zeroPad(hours, 2) + ':' + zeroPad(result.getMinutes(), 2) + ampm;
    return zeroPad(hours, 2) + ':' + zeroPad(mnt, 2) + ampm;

}

function zeroPad(num, places) {
    var zero = places - num.toString().length + 1;
    return Array(+(zero > 0 && zero)).join("0") + num;
}
function formatDT(__dt) {
    var year = __dt.getFullYear();
    var month = zeroPad(__dt.getMonth() + 1, 2);
    var date = zeroPad(__dt.getDate(), 2);
    var hours = zeroPad(__dt.getHours(), 2);
    var minutes = zeroPad(__dt.getMinutes(), 2);
    var seconds = zeroPad(__dt.getSeconds(), 2);
    return hours + ':' + minutes;
};

function TimeFormat(value) {
    
    var hours1 = Math.floor(value / 60);
    var minutes1 = value - (hours1 * 60);
    if (hours1.length == 1) hours1 = '0' + hours1;
    if (minutes1.length == 1) minutes1 = '0' + minutes1;
    if (minutes1 == 0) minutes1 = '00';
    if (hours1 >= 12) {
        if (hours1 == 12 && minutes1 == '00') {
            hours1 = hours1;
            minutes1 = minutes1 + " AM";
        } else {
            hours1 = hours1 - 12;
            minutes1 = minutes1 + " PM";
        }
    } else {
        hours1 = hours1;
        minutes1 = minutes1 + " AM";
    }
    if (hours1 == 0) {
        hours1 = 12;
        minutes1 = minutes1;
    }
    if (hours1<10) {
        hours1 = "0" + hours1;       
    }
    return hours1 + ':' + minutes1;
}

function clearData() {

    $("#_Sheduleid").hide();
    $("#DateRange").val("");
}
function fnGetDatetype_2() {

    GetWeekDate($("#DateRange").val());
    fnGetDatetype();
}
function fnGetDatetype_8() {

    GetWeekDate($("#DateRange").val());
    fnGetDatetype();
}
function fnGetDatetype_Slider() {
    
    GetWeekDate($("#DateRange").val());
    fnGetDatetype();
}
function fnGetDatetypeTimeZone() {

    if ($("#ZoneId").val() == "") {
        bootbox.alert("Please select time zone.")
        return false;
    } else {
        GetWeekDate($("#DateRange").val());
        fnGetDatetype();
    }
}

function GetWeekDate(date) {

        date = new Date(date)
        var day = date.getDay();
        if ($("input[name=TrainingWeekDateType]:checked").val() == 1) {
            //if (day == 1 || day == 2 || day == 3 || day == 4 || day == 5) {

            //} else {
            if (day == 0) {
                date = date.setDate(date.getDate() + 1);
                date = new Date(date);
            }
            if (day == 6) {
                date = date.setDate(date.getDate() + 2);
                date = new Date(date);
            }
            // }
        } else {

            //if (day == 0 || day == 6) {

            //} else {
            if (day == 1) {
                date = date.setDate(date.getDate() + 5);
                date = new Date(date);
            }
            if (day == 2) {
                date = date.setDate(date.getDate() + 4);
                date = new Date(date);
            }
            if (day == 3) {
                date = date.setDate(date.getDate() + 3);
                date = new Date(date);
            }
            if (day == 4) {
                date = date.setDate(date.getDate() + 2);
                date = new Date(date);
            }
            if (day == 5) {
                date = date.setDate(date.getDate() + 1);
                date = new Date(date);
            }
            //}
        }
        $("#_DateRange").val(getFormattedDate(date))

    }