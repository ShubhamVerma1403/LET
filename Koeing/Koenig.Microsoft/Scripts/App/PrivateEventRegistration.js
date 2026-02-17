$(function () {

    $("#PDate").datepicker();  

    $(".btnPrivateRegistered").click(function (e) {
        e.preventDefault();
        $('#CourseName').val('');
        var courseId = $(this).attr("pId");
        var desc = $(this).attr("pName");
        $('#PCourseId').val(courseId);
        $('#PCourseName').text(desc);

        $("#BookPrivateForm").show();
   
    });

    $("#BookPrivateForm").draggable({
        handle: ".modal-header"
    }); 

    $(".close").click(function () {
        $('#PName').next('span').hide();
        $('#PEmail').next('span').hide();
        $('#PPhone').next('span').hide();
        $("#PCompany").next('span').hide();
        $("#PCity").next('span').hide();
        $("#PDate").next('span').hide();
        $("#BookPrivateForm").hide();
    });

    $("#btnPrivatePopupClose").click(function () {

        $('#PName').next('span').hide();
        $('#PEmail').next('span').hide();
        $('#PPhone').next('span').hide();
        $("#PCompany").next('span').hide();
        $("#PCity").next('span').hide();
        $("#PDate").next('span').hide();

        $("#BookPrivateForm").hide();

    });

    $('#PPhone').keypress(function (e) {
        NumericOnly(e);
    });

    $("#btnPrivateSunmit").click(function () {
        if (!PrivateValidateUser()) {
            return false;
        }
        else {
            var model = new Object();
            model.courseName = $("#PCourseName").text();
            model.name = $("#PName").val();
            model.companyName = $("#PCompany").val();
            model.email = $("#PEmail").val();
            model.phoneNo = $("#PPhone").val();
            model.location = $("#PCity").val();
            model.dateRange = $("#PDate").val();
            model.type = $("#Type").val();
            //model.location = $("#Location").find("option:selected").text();
            //model.dateRange = $("#DateRange").find("option:selected").text();
            // alert(location);

            $.ajax({
                type: "POST",
                url: PrivateEventBookEmailUrl,
                data: JSON.stringify({ model }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response != null) {
                        alert("Thanks for registration.");
                        $("#PName").val('');
                        $("#PCompany").val('');
                        $("#PEmail").val('');
                        $("#PPhone").val('');
                        $("#PCity").val('');
                        $("#PDate").val('');
                        $("#BookPrivateForm").hide();
                    } else {
                        alert("Something went wrong");
                    }
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });
        }
    });

});


function PrivateValidateUser() {
    // event = event || window.event || event.srcElement;
    var return_val = true;
    if ($('#PName').val().trim() == '') {
        $('#PName').next('span').text('Please enter Name').show();
        return_val = false;
    } else {
        $('#PName').next('span').hide();
    }  
    if ($('#PEmail').val().trim() == '') {
        $('#PEmail').next('span').text('Please enter Email').show();
        return_val = false;
    } else {
        $('#PEmail').next('span').hide();
        if (fnValidateEmail($('#PEmail').val().trim()) == false) {
            $('#PEmail').next('span').text('Please enter valid Email').show();
            return_val = false;
        } else {
            $('#PEmail').next('span').text('Please enter Email').hide();
        }
    }
    if ($('#PCompany').val().trim() == '') {
        $('#PCompany').next('span').text('Please enter Company').show();
        return_val = false;
    } else {
        $('#PCompany').next('span').hide();
    }

    if ($('#PCity').val().trim() == '') {
        $('#PCity').next('span').text('Please enter City').show();
        return_val = false;
    } else {
        $('#PCity').next('span').hide();
    }

    if ($('#PDate').val().trim() == '') {
        $('#PDate').next('span').text('Please enter Date').show();
        return_val = false;
    } else {
        $('#PDate').next('span').hide();
    }

    if ($('#PPhone').val().trim() == '') {
        $('#PPhone').next('span').text('Please enter Phone no').show();
        return_val = false;
    } else {
        $('#PPhone').next('span').hide();
    }
    return return_val;
}

//function fnValidateEmail(email) {
//    var expr = /^([\w-\.]+@@([\w-]+\.)+[\w-]{2,4})?$/;
//    return expr.test(email);
//};

//function NumericOnly(e) {
//    var regex = new RegExp("^[0-9]+$");
//    var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
//    if (regex.test(str)) {
//        return true;
//    }
//    e.preventDefault();
//    return false;
//};