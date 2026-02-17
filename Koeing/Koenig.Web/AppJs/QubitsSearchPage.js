var scrollLoad = true;

let Index = 1;
$(document).ready(function () {

    $(".f1.show").each(function () {
        $(this).prev(".card-header").find(".fa").addClass("fa-chevron-down").removeClass("fa-chevron-right");
    });

    // Toggle plus minus icon on show hide of collapse element
    $(".f1").on('show.bs.collapse', function () {
        $(this).prev(".card-header").find(".fa").removeClass("fa-chevron-right").addClass("fa-chevron-down");
    }).on('hide.bs.collapse', function () {
        $(this).prev(".card-header").find(".fa").removeClass("fa-chevron-down").addClass("fa-chevron-right");
    });
   
    $('#radio2').prop('checked', true);
    var instance = new Mark(document.getElementById("accordionExample"));
    instance.mark($("#tag").val()); 
   

    //var items = $(".card");
   // var numItems = items.length;
    //var perPage = 20;
    //items.slice(perPage).hide();

    //$('#pagination-container').pagination({
    //    items: numItems,
    //    itemsOnPage: perPage,
    //    prevText: "&laquo;",
    //    nextText: "&raquo;",
    //    onPageClick: function (pageNumber) {
    //        var showFrom = perPage * (pageNumber - 1);
    //        var showTo = showFrom + perPage;
    //        items.hide().slice(showFrom, showTo).show();
    //    }
    //});
})

$(window).scroll(function () {
    if (scrollLoad && $(window).scrollTop() >= $(document).height() - $(window).height() - 500) {       
        fnSearchQubitsResult();
        var _instance = new Mark(document.getElementById("accordionExample"));
        _instance.mark($("#tag").val()); 
    }
});


function fnSearchQubitsResult() {   
    $.ajax({
        type: "POST",
        url: '/Comman/GetSearchQubitsResult',
        data: { PageIndex: Index, prefix: searchText }, //input parameters to action
        beforeSend: function () {
            var img = 'Processing </i><img src="../img/ajax-loader.gif" />';
            $('#pagination-container').html(img);
        },
        success: function (data) { 
            $('#pagination-container').html("");
            if (!data.NoMoredata) {
                Index = Index + 1;
                $("#accordionExample").append(data.HTMLString);   
               
            } else {
                scrollLoad = false;
            }

        }
        , error: function (data) {
            console.log(data)

        }
    });
}
