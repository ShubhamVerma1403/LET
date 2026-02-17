$(document).ready(function () {
    var img = '<div style="text-align: center;"><img src="../img/ajax-loader.gif" /><div>';
    $('#divSearchData').html(img);
    $("#tag").val($("#_tag").val())

})

window.onload = function () {


    $.ajax(
        {
            type: 'POST',
            url: '/home/GetSearchValue',
            data: { prefix: $("#_tag").val(), Id: $("#SearchId").val(), country: $("#country").val() }, //input parameters to action
            async: false,
            beforeSend: function () {
                var img = '<div style="text-align: center;"><img src="../img/ajax-loader.gif" /><div>';
                $('#divSearchData').html(img);
            },
            success: function (data) {
                $('#divSearchData').html("");
                let Count = 0;
                $('#_divSearchData').html("");
                $('#_divSearchData').html(data.HTMLString);
                Count = data.Count;
                //$(".rdiv").find("img").remove();
                //$(".rdiv").find("a").remove();               
                //$(".rdiv").mark($("#tag").val());
                if (Count > 0) {
                    $.each($(".rdiv"), function (i, rdiv) {
                        //$(rdiv).text($(rdiv).text().substr(0, 500)+"...");
                        $(rdiv).text($(rdiv).text().substr(0, 500) + "...");
                    });
                    $('#divSearchData').html($('#_divSearchData').html());
                    $('#_divSearchData').html("");

                    var instance = new Mark(document.getElementById("divSearchData"));
                    $("#_tag").val($("#_tag2").val());                   
                    if ($("#_tag3").length > 0) {
                         
                        $("#tag").val($("#_tag3").val());
                        instance.mark($("#_tag2").val());                        
                    } else {
                        $("#tag").val($("#_tag2").val());
                        instance.mark($("#_tag2").val());                        
                    }
                    
                }
                // jQuery Plugin: http://flaviusmatis.github.io/simplePagination.js/

                if ($("#SearchCount").val() > 20) {
                    var items = $(".list-wrapper .list-item");
                    var numItems = items.length;
                    var perPage = 20;
                    items.slice(perPage).hide();
                    $('#pagination-container').pagination({
                        items: numItems,
                        itemsOnPage: perPage,
                        prevText: "&laquo;",
                        nextText: "&raquo;",
                        onPageClick: function (pageNumber) {
                            var showFrom = perPage * (pageNumber - 1);
                            var showTo = showFrom + perPage;
                            items.hide().slice(showFrom, showTo).show();
                        }
                    });
                }
                if ($("#SearchCount").val() == 0) {
                    $("#CountryName").val($("#country").val());
                }

            }
            , error: function (data) {
                console.log(data)
                $('#divSearchData').html("");
            }
        });
}

function fnRedirect(_url) {

    $.ajax(
        {
            type: 'GET',
            url: '/Course/GetUpdateSearchValue',
            data: { Id: $("#SearchId").val(), RUrl: _url }, //input parameters to action
            async: false,
            success: function (data) {
            },
            error: function (data) {
                console.log(data)
            }
        });
    window.location.href = _url
}


function SerachOnSuccess(data) {
     
    window.location.href = '/Home/Thankyou';
}

function updateText(text) {
    $("#tag").val(text);
    $("#h5sechtext").hide();

}