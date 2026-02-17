let Index = 1;
let isresete = 1;
var scrollLoad = true;


var DcId =1;
var CWId = 1;

$(document).ready(function () {
    $(".card-header").click(function () {

        var hasClass = $(this).find(".fa").prop('class').includes('fa-minus')
        $(".card-header").find(".fa").removeClass("fa-minus").addClass("fa-plus")
        if (hasClass) {
            $(this).find(".fa").removeClass("fa-minus").addClass("fa-plus");
        } else {
            $(this).find(".fa").removeClass("fa-plus").addClass("fa-minus");
        }

        //$(this).find(".fa").removeClass("fa-plus").addClass("fa-minus");
    })
    var search = $('#myInput').val();
    var table=$('#myTable').DataTable({
        "aLengthMenu": [[50, 100, -1], [50, 100, "All"]],
        "iDisplayLength": 20,
        "paging": true,
        "ordering": false,
        "info": false,
        'language': {
            searchPlaceholder: "Course Name / Course Code / Vendor"
        },
        'aoColumnDefs': [{
            'bSortable': false,
            'aTargets': [-1]
        }]
    });
    $('input[type="search"]').val(search).trigger($.Event("keyup", { keyCode: 13 }));
   
    $('input[type="search"]').on('keyup', function () {
        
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

    fnSearchFilter();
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


function fnFlexiData() {
    $.ajax({
        type: "POST",
        url: '/Comman/GetILORecordingCourseResult',
        data: { PageIndex: Index, Country: _Country }, //input parameters to action
        beforeSend: function () {
            var img = 'Processing </i><img src="../img/ajax-loader.gif" />';
           // $('#pagination-container').html(img);
        },
        success: function (data) {
          //  $('#pagination-container').html("");
            if (!data.NoMoredata) {
               
                $("#BodyTable").append(data.HTMLString);
                fnSearchFilter();
            }
            else {
                scrollLoad = false;
            }

        }
        , error: function (data) {
            console.log(data)

        }
    });
}

function fnFlexiDataFilter() {

    var _type = $('input[name="rare-instant"]:checked').val();
    var search = $('input[type="search"]').val();
    if (_type === undefined) {
        bootbox.alert("Please select Rare Courses/Instant Courses ");
        return false;
    }
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/GetILORecordingCourseListPage',
            data: { Type: _type, Country: _Country, PageIndex: Index}, //input parameters to action
            async: false,
            success: function (data) {
                // $('#div-result') -> div in the main view
                $("#BodyTable").append(data.HTMLString);
                fnSearchFilter();
                
            }
        });
}
function addFilter() {
    $("#myInput").val("");
      Index = 1;
      scrollLoad = true;
    var _type = $('input[name="rare-instant"]:checked').val();
/*   var search = $('input[type="search"]').val();*/
    var search = $('#myInput').val();
    if (_type === undefined) {
        bootbox.alert("Please select Rare Courses/Instant Courses ");
        return false;
    }
    $.ajax(
        {
            type: 'POST',
            url: '/Comman/GetILORecordingCourseList',
            data: { Type: _type, Country: '@country' }, //input parameters to action
            async: false,
            success: function (data) {
                // $('#div-result') -> div in the main view
                $('#myTable').DataTable().clear().destroy();
                $('#BodyTable').empty();
                $('#BodyTable').html(data);
                   initTable();
                $('input[type="search"]').val(search).trigger($.Event("keyup", { keyCode: 13 }));
            }
        });
}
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
function GetIloEnqueryForm(input1, input2, input3, input4, input5, input6, input7, input8, input9, input10,input11) {
     
    var AssignmentId = input6;  
    var FlexiVendorId = input7;
    var TrainingDay = input8;
    var DcId = input9;
    var CWId = input10;
    var SelectedMailTextVal = "";
    var SelectedTextVal = "";
    var CWCTextVal = "NULL";
    var RemoteTextVal = "NULL";
    var FlexiFeeVal = 0;
    var RLFeeVal = 0;
    var FeePerPax = 0;
    var TotalCost = 0;//Number($(input).parent().parent().find("td:nth-child(7) .total").html());
    var flexiCost = Number($(input5).parent().parent().find("td:nth-child(5) input[type='checkbox']").val());
    var flexiCM = Number($(input5).parent().parent().find("td:nth-child(6) input[type='checkbox']").val());
    var flexiRL = Number($(input5).parent().parent().find("td:nth-child(7) input[type='checkbox']").val());
    var hdnval = Number($(input5).parent().parent().find("td:nth-child(5) input[type='hidden']").val());
    var isflexi = $(input5).parent().parent().find("td:nth-child(5) input[type='checkbox']").is(":checked");
    var iscw = $(input5).parent().parent().find("td:nth-child(6) input[type='checkbox']").is(":checked");    
    var isflexi = false;
    
    var Mode = 0;
    var ModeValue = "";
    var flexiCostinUSD = flexiCost;
    var CWInUSD = flexiCM;
    var RMTCostInUSD = flexiRL;
    var TotalINRInUSD = 0;
    if ($(input5).parent().parent().find("td:nth-child(5) input[type='checkbox']").is(":checked")) {
        FlexiFeeVal = flexiCost;
        TotalCost = TotalCost + flexiCost;
        SelectedTextVal = "Video";
        SelectedMailTextVal = "Flexi video";
        isflexi = true;
        TotalINRInUSD = TotalINRInUSD + flexiCostinUSD;
        Mode = 21;
    }
    if ($(input5).parent().parent().find("td:nth-child(6) input[type='checkbox']").is(":checked")) {
        CWCTextVal = "CourseWare"
        iscw = true;
        TotalCost = TotalCost + flexiCM;
        TotalINRInUSD = TotalINRInUSD + CWInUSD;
        if (Mode != 21) {
            Mode = 10;
            ModeValue = "10";
        }
        if (SelectedTextVal != "") {
            SelectedTextVal = SelectedTextVal + "+" + "Courseware";
            SelectedMailTextVal = SelectedMailTextVal + ", Courseware ";
        } else {
            SelectedTextVal = "Courseware";
            SelectedMailTextVal = "Courseware";
        }
    }
    if ($(input5).parent().parent().find("td:nth-child(7) input[type='checkbox']").is(":checked")) {
        RLFeeVal = flexiRL;
        RemoteTextVal = "Hands-On-Labs"
        TotalCost = TotalCost + flexiRL;
        TotalINRInUSD = TotalINRInUSD + RMTCostInUSD;
        if (Mode != 21) {
            Mode = 18;
            if (ModeValue != "") {
                ModeValue = "10,18";
            } else {
                ModeValue = "18";
            }
        }

        if (SelectedTextVal != "") {
            SelectedTextVal = SelectedTextVal + "+" + "Hands-On-Labs";
            SelectedMailTextVal = SelectedMailTextVal + " and LAB";
        } else {
            SelectedTextVal = "Hands-On-Labs";
            SelectedMailTextVal = "LAB";
        }
    } else {
        var _SelectedMailTextVal = SelectedMailTextVal.split(',').length;
        if (_SelectedMailTextVal == 2) {
            var _SelectedMailTextVal1 = SelectedMailTextVal.replace(",", " and");
            SelectedMailTextVal = _SelectedMailTextVal1;
        }
    }

    if (hdnval === 25 || hdnval === 46) {
        if (!isflexi) {
            bootbox.alert("Please select flexi video");
            return false;
        }
        if (!iscw) {
            bootbox.alert("Please select C/W");
            return false;
        }
    }
    if (input2 === 31) {
        if (!isflexi) {
            bootbox.alert("This course comes bundled in this courseware, Flexi recordings and certification(Exam)");
            $("#chk1").focus();
            return false;
        }
        if (!iscw) {
            $("#chk2").focus();
            bootbox.alert("This course comes bundled in this courseware, Flexi recordings and certification(Exam)");
            return false;
        }
    }

    if (hdnval === 8) {
        if (!isflexi) {
            bootbox.alert("This course comes bundled in this courseware and Flexi recordings are included");
            $("#chk1").focus();
            return false;
        }
        if (!iscw) {
            $("#chk2").focus();
            bootbox.alert("This course comes bundled in this courseware and Flexi recordings are included");
            return false;
        }
    }
     
    if (TotalCost > 0) {
        FeePerPax = TotalCost.toFixed();
        $.ajax(
            {
                type: 'POST',
                url: '/Comman/IloEnqueryForm',
                data: { CName: input1, Cid: input2, Country: _Country, Price: TotalCost, Currency: input4, VendorName: input11 }, //input parameters to action
                async: false,
                beforeSend: function () {
                    //$('#_CourseEnquery').show();
                    var img = '<img width="24" height="24" src="../img/ajax-loader.gif" />';
                    $('#_IloRecordingEnquery').html(img);
                },
                success: function (data) {
                    // $('#div-result') -> div in the main view
                    $('#_IloRecordingEnquery').empty();
                    $('#_IloRecordingEnquery').html(data);
                    //$('#SelectedTextVal').val(SelectedTextVal);
                    //$('#Price').val(TotalCost);
                    $('#_IloRecordingEnquery').empty();
                    $('#_IloRecordingEnquery').html(data);
                    $('#SelectedTextVal').val(SelectedTextVal);
                    $('#SelectedMailTextVal').val(SelectedMailTextVal);
                    $('#AssignmentId').val(AssignmentId);
                   // $('#Price').val(TotalCost);
                    $('#CoursewareType').val(CWCTextVal);
                    $('#TrainingDays').val(TrainingDay);
                    $('#TDays').val(TrainingDay);
                    $('#FeePerPax').val(FeePerPax);
                    $('#NetRevenuePerPax').val(TotalCost);
                    $('#TrainingCost').val(FlexiFeeVal);
                    $('#TotalFee').val(FeePerPax);
                    $('#TotalNR').val(TotalINRInUSD);
                    $('#dc_charges').val(RLFeeVal);
                    $('#TotalFeeWhiteout').val(FeePerPax);
                    $('#Mode').val(Mode);
                    if ($(input5).parent().parent().find("td:nth-child(7) input[type='checkbox']").is(":checked")) {
                       $('#DCId').val(DcId);
                    }
                    if ($(input5).parent().parent().find("td:nth-child(6) input[type='checkbox']").is(":checked")) {
                        $('#CWId').val(CWId);
                    }
                    $('#ModeValue').val(ModeValue);

                    $("#frmenquery").click();
                }
            });
    } else {

        bootbox.alert("Please select Flexi or C/W or  Remote Labs")
    }
}
function fnSearchFilter() {
    
    var input, filter, table, tr, td, i, txtValue;
    input = document.getElementById("myInput");
    filter = input.value.toUpperCase();
    table = document.getElementById("myTable");
    tr = table.getElementsByClassName("cls");
    for (i = 0; i < tr.length; i++) {
        td = tr[i].getElementsByTagName("td");

        tr[i].style.display = "none";

        for (var i2 = 0; i2 < td.length; i2++) {

            if (td[i2].innerHTML.replace(/\s/g, "").toUpperCase().indexOf(filter.replace(/\s/g, "")) > -1) {

                tr[i].style.display = "";


                continue;

            }
        }

    }
    $('#myTable tbody tr').each(function (i) { 
        if ($(this).css('display') != 'none') {
            $($(this).find('td')[0]).html(i + 1);
        }
    }); 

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

$('#customers-testimonials-flexi').owlCarousel({
    loop: true,
    center: true,
    items: 3,
    margin: 20,
    autoplay: true,
    dots:true,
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
