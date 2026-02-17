var PageIndex = 2;
var TotalCount = 312;
$("#pagingDiv").on("click", "a", function () {

    // alert("Page: " + $(this).attr("pn"));
    var In = $(this).attr("pn");
    fnGetCourseListV1(In);
    var result = Paging($(this).attr("pn"), 60, TotalCount, "myClass", "myDisableClass");
    $("#pagingDiv").html(result)
});
function Paging(PageNumber, PageSize, TotalRecords, ClassName, DisableClassName) {
    PageSize = 60;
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
function fnGetTechnology() {
    //$("#btnviewmore").hide();   
    $.ajax({
        type: "POST",
        url: '/Course/GetTechnology',
        data: { Index: PageIndex }, //input parameters to action
        beforeSend: function () {
            var img = 'Processing </i><img src="../img/ajax-loader.gif" />';
            $('#loaderTech').html(img);
        },
        success: function (data) {
            // $('#div-result') -> div in the main view
            
            $("#divTech").html(data.HTMLString); 
            var result = Paging(1, 60, TotalCount, "myClass", "myDisableClass");
            $("#pagingDiv").html(result)
            
            //if (data.Count != 9) {
            //    $("#btnviewmore").hide();
            //} else {
            //    $("#btnviewmore").show();
            //}

            //PageIndex = PageIndex + 1;
            ////$("#loadingdiv_fqa").hide();
            //$('#loaderTech').html("");
            
            //window.scrollBy(0, -window.innerHeight + 150);
            //$('.carousel').carousel({
            //    interval: 2500
            //})

           
        }
        , error: function (data) {
            console.log(data)

        }
    });
}


function fnGetCourseListV1(Index) {
    //$("#btnviewmore").hide();   
    $.ajax({
        type: "POST",
        url: '/Course/GetTechnology',
        data: { Index: PageIndex }, //input parameters to action
        beforeSend: function () {
            var img = 'Processing </i><img src="../img/ajax-loader.gif" />';
            $('#loaderTech').html(img);
        },
        success: function (data) {
            // $('#div-result') -> div in the main view

            $("#divTech").html(data.HTMLString);
            var result = Paging(Index, 60, TotalCount, "myClass", "myDisableClass");
            $("#pagingDiv").html(result)
 

        }
        , error: function (data) {
            console.log(data)

        }
    });
}
 

function fnEnquiry(input, input1) {
    
    $.ajax(
        {
            type: 'POST',
            url: '/Course/techEnqueryForm',
            // data: { }, //input parameters to action
            async: false,
            beforeSend: function () {
                //$('#_CourseEnquery').show();
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#_TehcEnquery').html(img);
            },
            success: function (data) {
                
                // $('#div-result') -> div in the main view
                $('#_TehcEnquery').empty();
                data = data.replace("techurl", input1);
                data = data.replace("techurlname", input);
                $('#_TehcEnquery').html(data);
                $("#TechName").val(input);

                $('input').on('keypress', function (e) {
                    if (e.which == 32) {
                        if ($(this).val() == "") {
                            return false;
                        } else {
                            return true;
                        }
                    }
                });

            }
        });
}

