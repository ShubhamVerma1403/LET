


//window.onload = function () {
$(document).ready(function () {

    $("#vBottomUpdateForm").submit(function (e) {
        if ($("#Date").val() == "") {
            e.preventDefault();
            bootbox.alert("Please select course with  date!");
        }
    });

    $("#BottomUpdateForm").submit(function (e) {
        var form = $("#BottomUpdateForm");
        form.validate();
        if (form.valid()) {

            if ($("#buttonENQ").find('.g-recaptcha-response').val() != '') {
                $("#Buttombtnformsubmit").hide();
                $("#Buttombtnsubmitloder").show();
            } else {
               
                bootbox.alert("Error: captcha is not valid.");
                return false;
            }
       
        }        
    });

    
    $("#CityEnquiry").rules("remove", "required");

    if ($("#_TId").length > 0) {
        $("#enquireModel_TechId").val($("#_TId").val());
    }
    if ($("#_VId").length > 0) {
        $("#enquireModel_VendorId").val($("#_VId").val());
    }
    if ($("#_CId").length > 0) {
        $("#enquireModel_CourseId").val($("#_CId").val());
    }

    if (bCountryId == '93') {
        $('#CityEnquiry').show();
        $('#CityInputLbl').show();
    }
    else {
        $('#CityEnquiry').hide();
        $('#CityInputLbl').hide();
    }
    hideOnLoad();
    $('#CountryEnquiry').change(function () {
        var value = $(this).val();
        $("#hfCountry").val($("#CountryEnquiry option:selected").text());
        
        if (value == '93') {
            $('#CityEnquiry option:eq(0)').attr('selected', 'selected');
            $('#CityEnquiry').show();
            $('#CityInputLbl').show();
            $('#ValCityEnquiry').show();
        } else if (value != '93') {
            $('#CityEnquiry').hide();
            $('#CityInputLbl').hide();
            $('#ValCityEnquiry').hide();
        } else {
            hideOnLoad();
        }
    });

    $('#CityEnquiry').change(function () {
        $("#hfCity").val($("#CityEnquiry option:selected").text());
    });

    $('input').on('keypress', function (e) {
        if (e.which == 32) {
            if ($(this).val().trim() == "") {
                $(this).val("");
                return false;
            } else {
                return true;
            }
        }
    });

    //};
});

function hideOnLoad() {

    $('#CityEnquiry').hide();
    $('#ValCityEnquiry').hide();
    if ($('#CountryEnquiry').val() == '93') {
        $('#CityEnquiry').show();
        $('#ValCityEnquiry').show();
    }
    else {
        $('#CityEnquiry').val('1');
    }

}


function OnAllBottamEnqSuccess(response) {

    if (response.IsVerifed) {
        if (response.IsStatus == true) {
            window.location.href = '/Home/Thankyou';            
        } else {
            bootbox.alert(response.Message);
        }
    } else {
        bootbox.alert("Your request already submitted. Please try again after 2 hours.")
    }
}
function validateForm() {
    $.validator.unobtrusive.parse('form');
}

function buttomfailure(res) {

}

function onBeginSubmit() {
 
};  