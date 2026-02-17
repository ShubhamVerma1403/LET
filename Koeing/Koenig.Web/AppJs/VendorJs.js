var _window = $(window), _scrollLock = true;
$(document).ready(function () {

    // Add minus icon for collapse element which is open by default
    $(".collapse.show").each(function () {
        $(this).prev(".card-header").find(".fa").addClass("fa-minus").removeClass("fa-plus");
    });
    // Toggle plus minus icon on show hide of collapse element
    $(".collapse").on('show.bs.collapse', function () {
        $(this).prev(".card-header").find(".fa").removeClass("fa-plus").addClass("fa-minus");
    }).on('hide.bs.collapse', function () {
        $(this).prev(".card-header").find(".fa").removeClass("fa-minus").addClass("fa-plus");
    });


    $(function () {
        $(".renderactionFeedback").each(function (i, n) {
            var $n = $(n),
                url = $n.attr('data-actionurl'),
                $this = $(this);
            $.get(url, function (data) {
                $this.html(data);
            });
        });
    });

    $(function () {
        $(".renderaction").each(function (i, n) {
            var $n = $(n),
                url = $n.attr('data-actionurl'),
                $this = $(this);
            $.get(url, function (data) {
                $this.html(data);
            });
        });
    });

    $("#Coursesearch").on("keyup", function () {
        // scroll();
        var value = $(this).val().toLowerCase();
        //$("#tbldata tbody tr").filter(function () {
        //    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)

        //});


        var input, table, tr, td, i;
        input = value.replace(/ /g, "").replace(/-/g, "").replace(/:/g, "");
        filter = input.toUpperCase();
        table = document.getElementById("tbldata");
        tr = table.getElementsByTagName("tr");
        var isdisplay = false;
        for (i = 0; i < tr.length; i++) {
            td = tr[i].getElementsByTagName("td")[1];
            if (td) {
                txtValue = td.textContent || td.innerText;
                if (txtValue.toUpperCase().replace(/ /g, "").replace(/-/g, "").replace(/:/g, "").indexOf(filter) > -1) {
                    tr[i].style.display = "";
                    isdisplay = true;
                } else {
                    tr[i].style.display = "none";
                }
            }
            addSerialNumber();
        }
        if (isdisplay == false) {
            var outString = value.replace(/[`~!@@#$%^&*()_|+\-=?;:'",.<>\{\}\[\]\\\/]/gi, '').replace(/  +/g, ' ').trim();
            var arr = outString.split(' ');
            for (var j = 0; j < arr.length; j++) {
                var text = arr[j];
                filter = text.toUpperCase();
                for (i = 0; i < tr.length; i++) {
                    td = tr[i].getElementsByTagName("td")[1];
                    if (td) {
                        txtValue = td.textContent || td.innerText;
                        if (txtValue.toUpperCase().replace(/ /g, "").replace(/-/g, "").replace(/:/g, "").indexOf(filter) > -1) {
                            tr[i].style.display = "";
                            isdisplay = true;
                        } else {
                            tr[i].style.display = "none";
                        }
                    }
                }

            }
            addSerialNumber();
        }
    });

    $("#Coursesearchtab").on("keyup", function () {
        // scroll();
        var value = $(this).val().toLowerCase();
        //$("#tbldata tbody tr").filter(function () {
        //    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
        //});
        var input, table, tr, td, i;
        input = value.replace(/ /g, "").replace(/-/g, "").replace(/:/g, "");
        filter = input.toUpperCase();
        table = document.getElementById("tbldata");
        tr = table.getElementsByTagName("tr");
        var isdisplay = false;
        for (i = 0; i < tr.length; i++) {
            td = tr[i].getElementsByTagName("td")[1];
            if (td) {
                txtValue = td.textContent || td.innerText;
                if (txtValue.toUpperCase().replace(/ /g, "").replace(/-/g, "").replace(/:/g, "").indexOf(filter) > -1) {
                    tr[i].style.display = "";
                    isdisplay = true;
                } else {
                    tr[i].style.display = "none";
                }
            }
        }
        if (isdisplay == false) {
            var outString = value.replace(/[`~!@@#$%^&*()_|+\-=?;:'",.<>\{\}\[\]\\\/]/gi, '').replace(/  +/g, ' ').trim();
            var arr = outString.split(' ');
            for (var j = 0; j < arr.length; j++) {
                var text = arr[j];
                filter = text.toUpperCase();
                for (i = 0; i < tr.length; i++) {
                    td = tr[i].getElementsByTagName("td")[1];
                    if (td) {
                        txtValue = td.textContent || td.innerText;
                        if (txtValue.toUpperCase().replace(/ /g, "").replace(/-/g, "").replace(/:/g, "").indexOf(filter) > -1) {
                            tr[i].style.display = "";
                            isdisplay = true;
                        } else {
                            tr[i].style.display = "none";
                        }
                    }
                }

            }

        }
    });
});
function OnSuccess(response) {
    //alert('test');
    //var message = "PaymentUrl: " + response.PaymentUrl;
    //alert(message);
    window.location.href = response.PaymentUrl;
}

function validateForm() {
    $.validator.unobtrusive.parse('form');
    //  return $('form').validate().form();
}
function OnEnqSuccess(response) {

    if (response == true) {
        window.location.href = Thankyou;
    }
}
function addSerialNumber() {
    var i = 1
    $('#tbldata tbody tr').each(function (index) {
        // $(this).find('td:nth-child(1)').html(index - 1 + 1);
        if ($(this).find('td:nth-child(1)').html() != "hidetd") {
            if (($(this).is(":visible"))) {
                $(this).find('td:nth-child(1)').html(i);
                i = i + 1;
            }
        }

    });
};
function ChangeCurrency(input) {
    inProgress = true;
    pageindex = 2;
    $("#loadingdiv").show();
    $.post(ChangeCurrencyUrl, { "pageindex": 1, "vid": VendorId, "country": country, "ChangeCurrency": $("#CurrencyId").val() }, function (data) {
        NoMoredata = data.NoMoredata;
        $("#trow").html(data.HTMLString);
        addSerialNumber();
        $("#loadingdiv").hide();
        inProgress = false;
        if (NoMoredata == true) { }
    });

}
function openVendorPopupSchdule(courseId, Country, cType, TType) {
   
    var IsCurr = $("#CurrencyId").val() == $("#Currency").val() ? false : true;
    var url = VendorPopupSchduleUrl;
    url = url.replace("-16", courseId);
    url = url.replace("indiaa", Country.replace(/ /g, "_"));
    url = url.replace("typeCC", cType);
    url = url.replace("TType", TType);
    url = url.replace("ChangeCurrencyVal", $("#CurrencyId").val());
    url = url.replace("IsChangeCurrencyVal", IsCurr);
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

//tblrow
var pageindex = 2;
var NoMoredata = false;
var inProgress = false;
$(window).scroll(function () {

    if ($(window).scrollTop() > Number($("#tblrow").height()) / 2 && !NoMoredata && !inProgress) {//$(window).scrollTop() > Number($("#tblrow").height()) / 2 && !NoMoredata && !inProgress
        inProgress = true;
        $("#loadingdiv").show();
        $.post(InfiniteScrollUrl, { "pageindex": pageindex, "vid": VendorId, "country": country, "ChangeCurrency": $("#CurrencyId").val() }, function (data) {
            $("#PageIndex").val(pageindex);
            $("#Currency").val($("#CurrencyId").val());
            pageindex = pageindex + 1;
            NoMoredata = data.NoMoredata;
            $("#trow").append(data.HTMLString);
            addSerialNumber();
            $("#loadingdiv").hide();
            inProgress = false;
            if (NoMoredata == true) { }
        });
    }
});

window.onload = function () {
    fnGetLogo();
    GetCurrency();
}


_window.scroll(function (event) {
    if (_scrollLock) {
        _scrollLock = false;
        fnGetButtomEnquery();
        fnFeedback();
        fnGetFAQ();

    }
})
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

function fnGetFAQ() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetVendorFAQ',
            data: { Id: VendorId }, //input parameters to action
            async: false,
            success: function (data) {
                $('#accordionExample').append(data.HTMLString);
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
        }
        , error: function (data) {
            console.log(data)

        }
    });
}