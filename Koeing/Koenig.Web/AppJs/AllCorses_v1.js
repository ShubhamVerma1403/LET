var controller = "AllCourse";
var Clist = ['india', 'mexico', 'africa'];
var i1 = 0;
var _CourseId;
var columns = null;
var _Cuurencyload;

columns =
    [
        {
            'data': "Id",
            'title': "Id",
            'visible': false
        },
        {
            'data': "CourseUrl",
            'title': "Course Url",
            'visible': false
        },
        {
            'data': "Ctype",
            'title': "Ctype",
            'visible': false
        },
        {
            "data": "SNo",
            'title': "Sr No",
            'sortable': false,
        },

        {
            "data": "CoursesCertifications",
            'title': "Courses/Certifications",
        },
        {
            "data": "ExamCode",
            'title': "Exam Code",
        },
        {
            "data": "CourseContents",
            'title': "Course Contents",
            'sortable': false,
        },
        {
            "data": "Duration",
            'title': "Duration",
        },
        {
            "data": "Fee",
            'title': "Fee*<select id='CurrencyId' onchange = 'ChangeCurrency(this)'></select>",
            //'sortable': false,
        },
        //{
        //    "data": "Dates",
        //    'title': "Dates",
        //},
        {
            'data': null,
            //'title': "Flexible 1-on-1 Dates",
            'title': '',
            'width': "95px",
            'class': "text-center",
            'sortable': false,
            'defaultContent':
                //'<div><button type="button" class="edit btn btn-warning btn-sm" >Enquire Now</button></div>'
                '<div><button type="button" class="edit btn btn-warning btn-sm" >More Details</button></div>'
        }

    ];

var dataTable = new KoenigDataTable(controller, columns, 20);

$(document).ready(function () {

    dataTable.EditRecord = function (row, data) {
        window.location.href = "/" + data.CourseUrl;

    }

    dataTable.KeyValue1 = Country;
    dataTable.Create();
    GetCurrency()
    dataTable.AfterLoad = function (row, data) {
        if (row.json.recordsTotal < 21) {
            $(".dataTables_paginate").hide();
            $(".dataTables_info").hide();
        } else {
            $(".dataTables_paginate").show();
            $(".dataTables_info").show();

        }
        if (i1 > 0) {
            $('html, body').animate({
                scrollTop: $(".dataTables_wrapper").offset().top
            }, 'fast');
        }
        i1 = i1 + 1;
    }
    //}
    if ($("#isGTR").prop('checked') == true) {
        AddFilter1();
    }
})
function ChangeCurrency(input) {
    dataTable.KeyValue1 = Country;
    dataTable.KeyValue2 = $(input).val();
    dataTable.KeyValue3 = VId;
    dataTable.KeyValue4 = TId;
    dataTable.KeyValue5 = $("#txtfromDate").val();
    dataTable.KeyValue6 = $("#txttoDate").val();
    dataTable.KeyValue7 = $("#isGTR").val();
    $('#Currency').val($(input).val());
    ChangeCurrencyalert($(input).val());
    dataTable.ReloadTable();
}

//function AddFilter() {
    
//    dataTable.KeyValue1 = Country;
//    dataTable.KeyValue2 = $('#Currency').val();
//    dataTable.KeyValue3 = VId;
//    dataTable.KeyValue4 = TId;
//    dataTable.KeyValue5 = $("#txtfromDate").val();
//    dataTable.KeyValue6 = $("#txttoDate").val();
//    dataTable.KeyValue7 = $("#isGTR").prop('checked') == true ? "IsGTR" : "IsNoGTR";
//    dataTable.ReloadTable();
//}
function AddFilter() {
    
    dataTable.KeyValue1 = Country;
    dataTable.KeyValue2 = $('#Currency').val();
    dataTable.KeyValue3 = $("#txtBudget").val() != "" ? $("#txtBudget").val() : "";
    dataTable.KeyValue4 = $("#stDuration").val() != "" ? $("#stDuration").val() : "";
    dataTable.KeyValue5 = $("#txtfromDate").val();
    dataTable.KeyValue6 = $("#txttoDate").val();
    dataTable.KeyValue7 = $("#isGTR").prop('checked') == true ? "IsGTR" : "IsNoGTR";
    dataTable.KeyValue8 = $("#isILT").prop('checked') == true ? "IsILT" : "";
    dataTable.KeyValue9 = $("#ILTCity").val() != "" ? $("#ILTCity").val() : "";
    dataTable.ReloadTable();
}


function GetCurrency() {
    $.ajax({
        type: "GET",
        url: '/Course/GetCurrency',
        data: { country: Country },
        success: function (data) {
            $.each(data.Currency, function (i, item) {

                $('#CurrencyId').append($('<option/>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
            $('#CurrencyId').val(data.csymbol);
            $('#Currency').val(data.csymbol);
            _Cuurencyload = data.csymbol;

        }
        , error: function (data) {
            console.log(data)

        }
    });
}


function ChangeCurrencyalert(input) {
    $.ajax({
        type: "GET",
        url: '/Vendor/ChangeCurrencyalert',
        data: { fromCurrency: _Cuurencyload, toCurrency: input },
        success: function (data) {
            console.log(data)
        }
        , error: function (data) {
            console.log(data)

        }
    });
}


function GetILTFee(htmlId) {

    var Cid = Number(_CourseId);
    var Cname = Country;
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



function NewopenVendorPopupSchdule(courseId, Country, cType, TType, Amount, CourseContent, Duration) {

    _CourseId = courseId;
    if (Amount == "On Request") {
        Amount = "";
    }
    var IsCurr = $("#CurrencyId").val() == $("#Currency").val() ? false : true;
    var url = NewVendorPopupSchduleUrl;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace("AmountVal", Amount);
    url = url.replace("Duration5", Duration);
    url = url.replace(/&amp;/g, "&");
    $("#dialog-edit-vender").dialog({
        title: 'Check Availability of Seat',
        autoOpen: false,
        resizable: true,
        height: 650,
        width: 800,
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
    //var EmailIcon = 'Check Availability of Seat &nbsp;&nbsp; <i class="fa fa-envelope-o" style="color:white;"></i> <a href="mailto:info@koenig-solutions.com" style="color:white;">info@koenig-solutions.com</a>';
    //var EmailIcon = '<a href="/microsoft-azure-administrator-training" target="_blank" style="text-decoration:underline;color:blue;"> AZ-104T00-A: Microsoft Azure Administrator</a><a href="/CourseContent/custom//202072608-AZ104T00AMicrosoftAzureAdministrator.pdf" target="_blank" style="text-decoration:none;">Course Content <img src="/images/download.png" /></a>';
    var EmailIcon = CourseContent;
    $(".ui-dialog-title").html("");
    $(".ui-dialog-title").append(EmailIcon);

    $("body").on("click", ".ui-widget-overlay", function () {
        $('#dialog-edit-vender').dialog("close");
    });

    $("#dialog-edit-vender").dialog('open');

    return false;
}
