var _window = $(window), _scrollLock = true;

var controller = "Vendor";
var Clist = ['india', 'mexico', 'africa'];
var countryList = ['bangladesh', 'bhutan', 'burma (myanmar)', 'burma', 'sri lanka', 'nepal', 'myanmar', 'india', 'australia']
var i1 = 0;
var _CourseId;
var _Cuurencyload;
var columns = null;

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
            'sortable': false,
        },
        //{
        //    "data": "Dates",
        //    'title': "Dates",
        //},
        {
            'data': null,
            'title': '',
            //'title': "Flexible 1-on-1 Dates",
            //'title': "Dates",
            'width': "95px",
            'class': "text-center",
            'sortable': false,
            'defaultContent':
                '<div><button type="button" class="edit btn btn-warning btn-sm" >More Details</button></div>'
            //'<div><button type="button" class="edit btn btn-warning btn-sm" >Enquire Now</button></div>'
            //'<div><button type="button" class="edit btn btn-warning btn-sm" >Enquire Now</button></div>'

        }

    ];




var dataTable = new KoenigDataTable(controller, columns, 20);

window.onload = function () {

    //GetCurrency();
    //fnGetLogo();
    fnGetFAQ();
}

function ChangeCurrency(input) {

    //CurrentPage = 0;
    dataTable.KeyValue1 = VendorId
    dataTable.KeyValue2 = country
    dataTable.KeyValue3 = $(input).val();
    dataTable.ReloadTable();
    $('#Currency').val($(input).val());
    //ChangeCurrencyalert($(input).val());
    dataTable.AfterLoad = function (row, data) {
        if (row.json.recordsTotal < 21) {
            $(".dataTables_paginate").hide();
            $(".dataTables_info").hide();
        } else {
            $(".dataTables_paginate").show();
            $(".dataTables_info").show();

        }
    }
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

function GetCurrency() {
    $.ajax({
        type: "GET",
        url: '/Course/GetCurrency',
        data: { country: country },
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

function openVendorPopupSchdule(courseId, Country, cType, TType, Amount) {

    _CourseId = courseId;
    if (Amount == "On Request") {
        Amount = "";
    }
    var IsCurr = $("#CurrencyId").val() == $("#Currency").val() ? false : true;
    var url = VendorPopupSchduleUrl;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
    url = url.replace("AmountVal", Amount);
    url = url.replace("VendorIdVal", VendorId);
    url = url.replace(/&amp;/g, "&");
    $("#dialog-edit-vender").dialog({
        title: 'Check Availability of Seat',
        autoOpen: false,
        resizable: true,
        height: 480,
        width: 710,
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

    $("body").on("click", ".ui-widget-overlay", function () {
        $('#dialog-edit-vender').dialog("close");
    });

    $("#dialog-edit-vender").dialog('open');

    return false;
}

_window.scroll(function (event) {
    if (_scrollLock) {
        _scrollLock = false;
        // fnGetLogo();
        dataTable.EditRecord = function (row, data) {
            window.location.href = "/" + data.CourseUrl;
            //let Price = "";
            //let duration = "";
            //let CourseContent = data.CoursesCertifications + " Course Content " + data.CourseContents;
            //duration = data.Duration.split(' ')[0];

            //if (typeof ($("#CurrencyId").val()) != "undefined") {
            //    Price = data.Fee.replace("Online", "").replace(",", "").replace("₹", "").replace("E", "").replace(":", "").replace($("#CurrencyId").val(), "").trim();
            //    if (Price.indexOf('</s>') != -1) {
            //        var _Price = Price.split('</s>')[1];
            //        Price = _Price.replace($("#CurrencyId").val(), "").replace(",", "").trim();
            //    }
            //}



            //if (VendorId == 7) {
            //    openVendorPopupSchdule(data.Id, country, data.Ctype, "", Price)
            //}
            //else { 
            //    if (data.Fee == "On Request") {
            //        openVendorPopupSchdule(data.Id, country, data.Ctype, "", Price, CourseContent, duration)

            //    } else {
            //        if (data.Ctype == "co") {
            //            NewopenVendorPopupSchdule(data.Id, country, data.Ctype, "", Price, CourseContent, duration)
            //        } else {
            //            openVendorPopupSchdule(data.Id, country, data.Ctype, "", Price)
            //        }
            //    }
            //}


        }
        dataTable.KeyValue1 = VendorId
        dataTable.KeyValue2 = country
        dataTable.KeyValue3 = CurrencyName;
        dataTable.Create();
        $('#VendorId').val(VendorId);
        $('#Country').val(country);
        dataTable.AfterLoad = function (row, data) {
            if (row.json.recordsTotal < 21) {
                $(".dataTables_paginate").hide();
                $(".dataTables_info").hide();
            } else {
                $(".dataTables_paginate").show();
                $(".dataTables_info").show();

            }

            if (row.json.recordsTotal == 21) {
                $(".dataTables_paginate").hide();
                $(".dataTables_info").hide();
            }
            if (i1 > 0) {
                $('html, body').animate({
                    scrollTop: $(".dataTables_wrapper").offset().top
                }, 'fast');
            }
            i1 = i1 + 1;
        }
        GetCurrency();
        //fnGetButtomEnquery();
        //fnFeedback();


    }
})

function fnFeedback() {
    $.ajax(
        {
            url: '/Widget/Feedback',
            data: { CourseId: VendorId, Type: 'Category', Country: country }, //input parameters to action
            beforeSend: function () {
                $('#div-Feedback').show();
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#div-Feedback').html(img);
            },
            success: function (data) {

                // $('#div-result') -> div in the main view

                $('#div-Feedback').html(data);
            }
        });
}

function fnGetButtomEnquery() {
    $.ajax(
        {
            type: 'POST',
            url: '/Course/GetButtomEnquery',
            data: { Country: country }, //input parameters to action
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

function fnGetFAQ() {

    //$.ajax(
    //    {
    //        type: 'POST',
    //        url: '/course/GetVendorFAQ',
    //        data: { Id: VendorId }, //input parameters to action
    //        async: false,
    //        success: function (data) {
    //            if (data.HTMLString == "") {
    //                $("#faqval").hide();
    //            } else {
    //                $('#accordionExample').append(data.HTMLString);
    //            }
    //        }
    //        , error: function (data) {
    //            console.log(data)

    //        }
    //    });



    //if ($('#accordionExample').html() != "") {
    if ($.trim($("#accordionExample").html()) != '') {
        $("#faqval").show();
    } else {
        $("#faqval").hide();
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
            data: { country: country, Name: "", Email: "" }, //input parameters to action
            async: false,
            beforeSend: function () {
                //$('#_CourseEnquery').show();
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

function OnEnqSuccess(response) {
    if (response == true) {
        //window.location.href = 'Home/Thankyou';
        bootbox.alert("We acknowledge your request for a demo. We will contact you shortly (usually within 2 hours).");
    }
}
function fnGetLogo() {
    $.ajax(
        {

            type: "POST",
            url: '/Course/GetLogo',
            data: { Type: '1', Id: VendorId }, //input parameters to action
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#div_logo').html(img);
            },

            success: function (data) {

                // $('#div-result') -> div in the main view

                $("#div_logo").html(data);

            }
        });
}
function GetILTFee(htmlId) {

    var Cid = Number(_CourseId);
    var Cname = country;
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

setTimeout(function () {

    if (VendorId == 32) {
        //if (countryList.indexOf(country.toLowerCase()) == -1) {            
        //    $("#awsText").show();
        //}

        $.ajax(
            {
                type: 'POST',
                url: '/Comman/AllowAWS',
                data: { country: country },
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

function FAQClickTrack(input, inp) {

    //var fid = $(input).parent().attr("id");
    //$.ajax(
    //    {
    //        type: 'POST',
    //        url: '/Comman/FAQClickTrack',
    //        data: { PageId: VendorId, PageType: 'Vendor', PageTypeId: 2, FAQId: fid },
    //        success: function (data) {
    //        }
    //        , error: function (data) {
    //            console.log(data)
    //        }
    //    });

    var fid = $(input).parent().attr("id");
    var Q = $(input).text().trim();
    var Ans = $(input).parent().parent().children(':nth-child(2)').children().html().trim();
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/AutoFAQClickTrack',
            data: { PageId: VendorId, PageType: 'Vendor', PageTypeId: 2, FAQId: fid, Question: Q, Answer: Ans, FAQType: inp },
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
            data: { PageId: VendorId, PageType: 'Vendor', PageTypeId: 2, FAQId: fid },
            success: function (data) {
            }
            , error: function (data) {
                console.log(data)
            }
        });
}