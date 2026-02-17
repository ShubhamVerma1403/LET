$(document).ready(function () {



    if ($("#_TId").length > 0) {
        $("#enquireModel_TechId").val($("#_TId").val());
    }
    if ($("#_VId").length > 0) {
        $("#enquireModel_VendorId").val($("#_VId").val());
    }
    if ($("#_CId").length > 0) {
        $("#enquireModel_CourseId").val($("#_CId").val());
    }

    if ('@Model.enquireModel.CountryId' == '93') {
        $('#CityEnquiry').show();
        $('#CityInputLbl').show();
    }
    else {
        $('#CityEnquiry').hide();
        $('#CityInputLbl').hide();
    }
    hideOnLoad(); // add this line
    //alert('Hi');
    // $('#CityEnquiry').hide();
    // alert('Hi');
    $('#CountryEnquiry').change(function () {
        var value = $(this).val();
        $("#hfCountry").val($("#CountryEnquiry option:selected").text());
        //alert($('#hfCountry').val())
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
});

$(function () {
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


});