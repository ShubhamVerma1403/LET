var scrollLoad = true;
let Index = 1;
$(window).scroll(function () {
    if (scrollLoad && $(window).scrollTop() >= $(document).height() - $(window).height() - 500) {
        fnSearchQubitsResult();
    }
});

function fnSearchQubitsResult() {
    $.ajax({
        type: "POST",
        url: '/Search/GetSearchQuiz',
        data: { PageIndex: Index, prefix: searchText}, //input parameters to action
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


//$("#txtSearch").bind("propertychange change keyup paste input", function () {

//    Index = 0;
//    fnOnTextChangeSearchQubitsResult(this)
//    scrollLoad = true;
//    Index = 1;
//});

//function fnOnTextChangeSearchQubitsResult(input1) {
//    debugger;
//    $.ajax({
//        type: "POST",
//        url: '/Comman/GetSearchQuizResult',
//        data: { PageIndex: Index, prefix: searchText, searchKey: $(input1).val().trim() }, //input parameters to action
//        beforeSend: function () {
//            var img = 'Processing </i><img src="../img/ajax-loader.gif" />';
//            $('#pagination-container').html(img);
//        },
//        success: function (data) {
//            $('#pagination-container').html("");
//            $("#accordionExample").html(data.HTMLString);
//        }
//        , error: function (data) {
//            console.log(data)

//        }
//    });
//}
