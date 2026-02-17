var _PageIndex = 1;
var NoMoreData = true


window.addEventListener('scroll', () => {

    if (window.scrollY + (2000 * 2) + window.innerHeight >= document.documentElement.scrollHeight) {

        if (NoMoreData) {
            fnGetFeedbackList(_PageIndex)
            _PageIndex = _PageIndex + 1;
        }
    }
})


function fnGetFeedbackList(Index) {

    $.ajax(
        {
            type: "POST",
            url: '/Comman/GetIntoxicatingFB',
            data: { index: Index }, //input parameters to action
            //beforeSend: function () {
            //    var img = '<img src="../img/ajax-loader.gif" />';
            //    $('#loaderid').html(img);
            //},
            success: function (data) {

                //$("#loaderid").html("");
                //   $("#divCourseList").html("");
                $("#Intoxicating").append(data);
                _PageIndex = _PageIndex + 1;
                if (data == "") {
                    NoMoreData = false;
                }

            }
        });
}