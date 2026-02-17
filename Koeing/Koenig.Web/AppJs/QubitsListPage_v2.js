let Index = 1;
let isresete = 1;
var scrollLoad = true;


var DcId = 1;
var CWId = 1;

$(document).ready(function () {
    var search = $('#myInput').val();
    var table = $('#myTable').DataTable({
        "aLengthMenu": [[50, 100, -1], [50, 100, "All"]],
        "iDisplayLength": 20,
        "paging": true,
        "ordering": false,
        "info": false,
        'language': {
            searchPlaceholder: "Course Name / Course Code / Vendor / Exam Code"
        },
        'aoColumnDefs': [{
            'bSortable': false,
            'aTargets': [-1]
        }],
        "fnDrawCallback": function (oSettings) {
          
            //if ($('#myTable tr').length < 21) {
            if (oSettings.aoData <= 20) {
                $('.dataTables_paginate').hide();
            }
            // }
        }
    });
    $('input[type="search"]').val(search).trigger($.Event("keyup", { keyCode: 13 }));

    $('input[type="search"]').on('keyup', function () {
        debugger;
        $('.column_search').val("");
    })

    $('.column_search').on('keyup', function () {

        table
            //.column($(this).parent().index())
            .search(this.value)
            .draw();
        $('input[type="search"]').val("");
        debugger;

        // var rowpos = $('#myTable tr:last').position(); 
        //// $(".column_search").get(0).scrollTop(0, 0);
        // $('.column_search').offset().top
        // var dd = $('.column_search').position();
        // var pos = $('body').scrollTop();
        // $('.column_search').scrollintoview();
        var _length = $('#myTable tr').length;
        if (_length - 10 > 0) {
            $('#myTable tr').eq(_length - 10).get(0).scrollIntoView();
        } else if (_length - 5 > 0) {
            $('#myTable tr').eq(_length - 5).get(0).scrollIntoView();
        } else {
            $('#myTable_filter').get(0).scrollIntoView();
        }


    });
    // paginateScroll();

    //fnSearchFilter();
    $(".video-link").each(function () {
        $(this).click(function () {

            //var vdoUrl = $(this).attr("video-src"); //get video sample video src
            var vdoUrl = $(this).attr("videoUrl"); //get video sample video src
            var vdohtml = $(this).attr("data-title"); //get video sample button text
            //var symbol = $("#video")[0].src.indexOf("?") > -1 ? "&" : "?";
            $("#video-name").html(vdohtml); //set video sample button text
            //$("#video").attr('src', vdoUrl) //set video sample video src
            //$("#video")[0].src += symbol + "autoplay=1"; //on click sample video



            $.ajax({
                type: 'Get',
                url: '/Comman/GetYoutubeView',
                data: { vurl: vdoUrl }, //input parameters to action
                async: true,
                success: function (data) {
                    $("#youtubevideo").html(data);

                    $("iframe#video").attr("src", $("iframe#video").attr("src").replace("autoplay=0", "autoplay=1"));
                }
            });
        });
    });

    $('#myModal').on('hidden.bs.modal', function () {

        $('#video').attr('src', '');
    })
    $(window).scrollTop(0);
    $(window).scroll(function () {
        if ($(document).scrollTop() > 25) {
            $(".ew-content").addClass("fade-in");
        }
    });

});

//$(window).scroll(function () {   
//    if (scrollLoad && $(window).scrollTop() >= $(document).height() - ($(window).height() + 800)) {
//        if ($("input:radio[name='rare-instant']").is(":checked")) {
//            fnFlexiDataFilter();
//        } else {
//            fnFlexiData(); 
//        }        
//        Index = Index + 1;      
//    }

//});



function initTable() {
    return $('#myTable').dataTable({
        "aLengthMenu": [[50, 100, -1], [50, 100, "All"]],
        "iDisplayLength": 50,
        'language': {
            searchPlaceholder: "Course Name / Course Code / Vendor"
        },
        'aoColumnDefs': [{
            'bSortable': false,
            'aTargets': [-1]
        }]
    });
}

function paginateScroll() {
    $('html, body').animate({
        scrollTop: $(".dataTables_wrapper").offset().top
    }, 0);
    $(".paginate_button").unbind('click', paginateScroll);
    $(".paginate_button").bind('click', paginateScroll);
}

function _OnSuccess(response) {
    if (response.IsVerified) {
        if (response.IsStatus) {

            $("#divStrip").html(response.StripHTMLString);

            $("#btnenclose").click();
            setTimeout(
                function () {

                    $(".stripe-button-el").click();
                }, 5000);

        } else {
            window.location.href = '/Home/Thankyou';
        }
    } else {
        $("#btnenclose").click();
        bootbox.alert("Your request already submitted. Please try again after 2 hours.")
    }

}

function GetEnqueryForm(price, currency, cname, cid, TrainingDay, type) {

    var TotalINRInUSD = 0
    var TotalCost = price;
    var Mode = 22;
    if (type == 1) {
        TotalINRInUSD = 1600;
    } else {
        TotalINRInUSD = 16231;
    }

    $.ajax(
        {
            type: 'POST',
            url: '/QubitsTest/EnqueryForm',
            data: { CName: cname, Cid: cid, Country: _Country, Price: TotalCost, Currency: currency },
            async: false,
            beforeSend: function () {
                var img = '<img width="24" height="24" src="../img/ajax-loader.gif" />';
                $('#_EnqueryModel').html(img);
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#_EnqueryModel').empty();
                $('#_EnqueryModel').html(data);
                $('#Price').val(TotalCost);
                $('#TrainingDays').val(TrainingDay);
                $('#TDays').val(TrainingDay);
                $('#FeePerPax').val(price);
                $('#NetRevenuePerPax').val(TotalCost);
                $('#TrainingCost').val(price);
                $('#TotalFee').val(price);
                $('#TotalNR').val(TotalINRInUSD);
                $('#TotalFeeWhiteout').val(price);
                $('#Mode').val(Mode);
                $('#QType').val(type);
                $("#frmenquery").click();
            }
        });

}


//function FnEnqueryForm(currency, cid, TrainingDay, type) {

//    var TotalINRInUSD = 0
//    var TotalCost = price;
//    var Mode = 22;
//    if (type == 1) {
//        TotalINRInUSD = 1600;
//    } else {
//        TotalINRInUSD = 16231;
//    }

//    $.ajax(
//        {
//            type: 'POST',
//            url: '/QubitsTest/EnqueryForm',
//            data: { CName: '', Cid: cid, Country: _Country,Currency: currency },
//            async: false,
//            beforeSend: function () {
//                var img = '<img width="24" height="24" src="../img/ajax-loader.gif" />';
//                $('#_EnqueryModel').html(img);
//            },
//            success: function (data) {
//                // $('#div-result') -> div in the main view
//                $('#_EnqueryModel').empty();
//                $('#_EnqueryModel').html(data);
//               // $('#Price').val(TotalCost);
//                $('#TrainingDays').val(1);
//                $('#TDays').val(1);
//               // $('#FeePerPax').val(price);
//                //$('#NetRevenuePerPax').val(TotalCost);
//              //  $('#TrainingCost').val(price);
//                //$('#TotalFee').val(price);
//               // $('#TotalNR').val(TotalINRInUSD);
//                //$('#TotalFeeWhiteout').val(price);
//                //$('#Mode').val(Mode);
//              //  $('#QType').val(type);
//                $("#frmenquery").click();
//            }
//        });

//}

 

function FnEnqueryForm(price, currency, cname, TrainingDay, type, _Mode, _Cid, _cname, cls = "ps") {
    
    var TotalINRInUSD = 0
    var TotalCost = price;
    if (type == 1) {
        TotalINRInUSD = 1600;
    } else {
        TotalINRInUSD = 16231;
    }
    if (_Mode == 25) {
        _cname = cname;
    }
    $.ajax(
        {
            type: 'POST',
            url: '/QubitsTest/EnqueryForm',
            data: { CName: _cname, Cid: _Cid, Price: TotalCost, Country: _Country, Currency: currency, Mode: _Mode },
         //   async: false,
            beforeSend: function () { 
                $("." + cls).show();
            },
            success: function (data) {
                $('#_EnqueryModel').empty();
                $('#_EnqueryModel').html(data);
                $('#Price').val(TotalCost);
                $('#TrainingDays').val(TrainingDay);
                $('#TDays').val(TrainingDay);
                $('#FeePerPax').val(price);
                $('#NetRevenuePerPax').val(TotalCost);
                $('#TrainingCost').val(price);
                $('#TotalFee').val(price);
                $('#TotalNR').val(TotalINRInUSD);
                $('#TotalFeeWhiteout').val(price);
                $('#Mode').val(_Mode);
                $('#QType').val(type);
                $('#CourseName').val(cname);
                $("#frmenquery").click();
                $("." + cls).hide();
            }
        });
}
 
function FnEnqueryINDForm(price, currency, cname, TrainingDay, _type, _Mode, _Cid, _cname, cls = "sp") {
    debugger;
    var TotalCost = Number(price);
    TotalCost = TotalCost + (TotalCost * 18 / 100);
    TotalCost = TotalCost.toFixed()
    if (_Mode == 25) {
        _cname = cname;
    }
    $.ajax(
        {
            type: 'POST',
            url: '/QubitsTest/IndEnqueryForm',
            data: { CName: _cname, Cid: _Cid, Country: _Country, Price: TotalCost, Currency: currency, type: _type, Mode: _Mode }, //input parameters to action
            //async: false,
            beforeSend: function () {
                $("." + cls).show();
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#_EnqueryModel').empty();
                $('#_EnqueryModel').html(data);
                $('#Price').val(TotalCost);
                $('#TrainingDays').val(TrainingDay);
                $('#TDays').val(TrainingDay);
                $('#FeePerPax').val(FeePerPax);
                $('#NetRevenuePerPax').val(TotalCost);
                $('#TrainingCost').val(price);
                $('#TotalFee').val(price);
                $('#TotalNR').val(TotalCost);
                $('#TotalFeeWhiteout').val(price);
                $('#Mode').val(_Mode);
                $("#frmenquery").click();
                $("." + cls).hide();
            }
        });
}

function GetIndaiEnqueryForm(price, currency, cname, cid, TrainingDay) {


    var TotalCost = Number(price);
    var Mode = 22;

    TotalCost = TotalCost + (TotalCost * 18 / 100);
    TotalCost = TotalCost.toFixed()
    $.ajax(
        {
            type: 'POST',
            url: '/QubitsTest/IndEnqueryForm',
            data: { CName: cname, Cid: cid, Country: _Country, Price: TotalCost, Currency: currency }, //input parameters to action
            async: false,
            beforeSend: function () {
                //$('#_CourseEnquery').show();
                var img = '<img width="24" height="24" src="../img/ajax-loader.gif" />';
                $('#_EnqueryModel').html(img);
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#_EnqueryModel').empty();
                $('#_EnqueryModel').html(data);
                $('#Price').val(TotalCost);
                $('#TrainingDays').val(TrainingDay);
                $('#TDays').val(TrainingDay);
                $('#FeePerPax').val(FeePerPax);
                $('#NetRevenuePerPax').val(TotalCost);
                $('#TrainingCost').val(price);
                $('#TotalFee').val(price);
                $('#TotalNR').val(TotalCost);
                $('#TotalFeeWhiteout').val(price);
                $('#Mode').val(Mode);
                $("#frmenquery").click();
            }
        });

}
$('#customers-testimonials-flexi').owlCarousel({
    loop: true,
    center: true,
    items: 3,
    margin: 20,
    autoplay: true,
    dots: true,
    autoplayTimeout: 10000,
    smartSpeed: 600,
    responsive: {
        0: {
            items: 1
        },
        600: {
            items: 3
        }
    }
});




function FnEnqueryFormBuy(price, currency, cname, TrainingDay, type, _Mode, _Cid, _cname, cls = "ps") {

    var TotalINRInUSD = 0
    var TotalCost = price;
    if (type == 1) {
        TotalINRInUSD = 1600;
    } else {
        TotalINRInUSD = 16231;
    }
    if (_Mode == 25) {
        _cname = cname;
    }
    $.ajax(
        {
            type: 'POST',
            url: '/QubitsTest/EnqueryForm',
            data: { CName: _cname, Cid: _Cid, Price: TotalCost, Country: _Country, Currency: currency, Mode: _Mode },
            //   async: false,
            beforeSend: function () {
                $("." + cls).show();
            },
            success: function (data) {
                $('#_EnqueryModel').empty();
                $('#_EnqueryModel').html(data);
                $('#Price').val(TotalCost);
                $('#TrainingDays').val(TrainingDay);
                $('#TDays').val(TrainingDay);
                $('#FeePerPax').val(price);
                $('#NetRevenuePerPax').val(TotalCost);
                $('#TrainingCost').val(price);
                $('#TotalFee').val(price);
                $('#TotalNR').val(TotalINRInUSD);
                $('#TotalFeeWhiteout').val(price);
                $('#Mode').val(_Mode);
                $('#QType').val(type);
                $('#CourseName').val(cname);
                $("#frmenquery").click();
                $("." + cls).hide();
            }
        });
}

function FnEnqueryINDFormBuy(price, currency, cname, TrainingDay, _type, _Mode, _Cid, _cname, cls = "sp") {
    
    var TotalCost = Number(price);
    TotalCost = TotalCost + (TotalCost * 18 / 100);
    TotalCost = TotalCost.toFixed()
    if (_Mode == 25) {
        _cname = cname;
    }
    $.ajax(
        {
            type: 'POST',
            url: '/QubitsTest/IndEnqueryForm',
            data: { CName: _cname, Cid: _Cid, Country: _Country, Price: TotalCost, Currency: currency, type: _type, Mode: _Mode }, //input parameters to action
            //async: false,
            beforeSend: function () {
                $("." + cls).show();
            },
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#_EnqueryModel').empty();
                $('#_EnqueryModel').html(data);
                $('#Price').val(TotalCost);
                $('#TrainingDays').val(TrainingDay);
                $('#TDays').val(TrainingDay);
                $('#FeePerPax').val(FeePerPax);
                $('#NetRevenuePerPax').val(TotalCost);
                $('#TrainingCost').val(price);
                $('#TotalFee').val(price);
                $('#TotalNR').val(TotalCost);
                $('#TotalFeeWhiteout').val(price);
                $('#Mode').val(_Mode);
                $('#CourseName').val(cname);
                $("#frmenquery").click();
                $("." + cls).hide();
            }
        });
}