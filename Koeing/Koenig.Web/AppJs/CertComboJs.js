var _window = $(window), _scrollLock = true;

/*$(document).ready(function () {*/
window.onload = function () {

    var formatedPrice = numberWithCommas($("#ChangePrice").html());
    $("#ChangePrice").html(formatedPrice);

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
}
/*});*/
//window.onload = function () {
//  //  fnGetLogo();

//}
function fnGetVenue(input) {

    $("#VenueDetail").dialog({
        title: 'Venue Detail',
        autoOpen: false,
        resizable: false,
        height: 250,
        width: 500,
        show: { effect: 'drop', direction: "up" },
        modal: true,
        draggable: true,
        open: function (event, ui) {
            $.ajax({
                url: VenueUrl,
                type: 'POST',
                data: { Id: input },
                success: function (data) {

                    $("#tblVenueDetail").html(data);


                },
                error: function (data) {
                    bootbox.alert(data.statusText);
                }
            });
        },
        close: function (event, ui) {
            $(this).dialog('close');
        }
    });
    $("#VenueDetail").dialog('open');

    return false;
}
function ChangeCurrency(input) {
    //$.get(ChangeCurrencyCertUrl, { CourseId: CertifID, Currency: $(input).val(), Country: country }, function (data) {
    //    if (data) {
    //        $("#ChangePrice").html(data);
    //        ChangeCurrencyalert($(input).val());
    //    }
    //})

    var Currecy = "";
    if ($("#Show_domestic_or_international").val() == "Domestic") {
        Currecy = "INR";
    } else {
        Currecy = "USD";
    }
    

    $.ajax({
        type: 'POST',
        url: '/Course/GetConvertedPrice',
        data: { fromCurrency: Currecy, Amount: BasePrice, ToCurrency: $(input).val() }, //input parameters to action
        success: function (data) {
           
            var ChangePrice = numberWithCommas(Number(data.Amount));
            $("#ChangePrice").html(ChangePrice)
            //$("#spnAmount").html(ChangePrice)
            ChangeCurrencyalert($(input).val());
        }
        , error: function (data) {
            console.log(data)

        }
    })

}
_window.scroll(function (event) {
    
    if (_scrollLock) {
        fnGetOnlineSchedule();
        fnFeedback();
        _scrollLock = false;
    }
})


function fnGetOnlineSchedule() {

    $.ajax(
        {
            type: 'POST',
            url: '/course/GetCertCalFaq',
            //data: { CourseId: _CourseId, Country: _Country, Price: _Price, MetaDescription: _MetaDescription, CourseName: _CourseNames }, //input parameters to action
            data: { Id: CertifID, Country: country }, //input parameters to action
            async: false,
            beforeSend: function () {
                var img = '<img src="../img/ajax-loader.gif" />';
                $('#certDate').html(img);
            },
            success: function (data) {
                $('#certDate').html(data.HTMLString);
                $('#divfaq').html(data.FAQHTMLString);
                $.each(data.Currency, function (i, item) {

                    $('#CurrencyId').append($('<option/>', {
                        value: item.Value,
                        text: item.Text
                    }));
                });
                $('#CurrencyId').val(Currency);
                $('#spnCurrencyId').html(Currency)


                $.each(data.SEOCalendor, function (index, item) {

                    var el = document.createElement('script');
                    el.type = 'application/ld+json';
                    el.text = JSON.stringify({

                        "@context": "http://schema.org",
                        "@type": "EducationEvent",
                        "name": Name,
                        "description": MetaDescription,
                        "performer": "Koenig Solutions",
                        "image": data.logoPath,
                        "eventStatus": "https://schema.org/EventScheduled",
                        "eventAttendanceMode": "https://schema.org/OnlineEventAttendanceMode",
                        "location":
                        {
                            "@type": "Place",
                            "name": "Koenig Campus B-39, Plot No. 70",
                            "address": {
                                "@type": "PostalAddress",
                                "name": "New Delhi,India"
                            }
                        },
                        "offers":
                        {
                            "@type": "AggregateOffer",
                            "lowPrice": Price,
                            "url": "https://www.koenig-solutions.com/",
                            "availability": "http://schema.org/InStock",
                            "validFrom": item.StartDate,
                            "price": Price,
                            "priceCurrency": Currency
                        },
                        "startDate": item.StartDate,
                        "endDate": item.EndDate,
                        "url": "https://www.koenig-solutions.com/",
                        "duration": "",
                        "organizer": {
                            "@type": "Organization",
                            "name": "Koenig Solutions Pvt. Ltd.",
                            "url": "https://www.koenig-solutions.com/"
                        }
                    }
                    );
                    document.querySelector('head').appendChild(el);
                })
            },
            error: function (data) {
                console.log(data)

            }
        });
}

function fnFeedback() {
    $.ajax(
        {
            url: '/Widget/Feedback',
            data: { CourseId: CertifID, Type: 'Certification', Country: country }, //input parameters to action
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

function ChangeCurrencyalert(input) {
    $.ajax({
        type: "GET",
        url: '/Vendor/ChangeCurrencyalert',
        data: { fromCurrency: Currency, toCurrency: input },
        success: function (data) {
            console.log(data)
        }
        , error: function (data) {
            console.log(data)

        }
    });
}


function numberWithCommas(x) {

    return x.toString().replace(/(\d)(?=(\d\d\d)+(?!\d))/g, "$1,");
    //return x.toString().replace(/\B(?<!\.\d*)(?=(\d{3})+(?!\d))/g, ",");
}



if (IsMobileDevice) {
    var $window1 = $(window), scrollLock = true;
    $window1.scroll(function (event) {
        if (scrollLock) {
            var AllUrl = $("#_url").val();
            var arrurl = AllUrl.split('#');
            for (var i = 0; i < arrurl.length; i++) {
                var _url = arrurl[i];
                var _urlsplit = _url.split('.')
                var _url1 = _urlsplit[_urlsplit.length - 1];
                if (_url1 == "pdf") {

                    $.ajax({
                        type: "POST",
                        url: '/Course/GetPDf',
                        data: { Id: _url }, //input parameters to action
                        async: false,
                        success: function (data) {
                            var id = "pdf" + i;
                            $("#" + id).html(data);
                        }
                    });
                }
            }
        }
        scrollLock = false;
    });
}


