var _PageIndex = 2;
var _PageIndex2 = -1;
var NoMoreData = true;
var NoMoreData1 = true;

window.addEventListener('scroll', () => {
     
    if (window.scrollY + (2000 * 2) + window.innerHeight >= document.documentElement.scrollHeight) {

        if (NoMoreData) {
            fnGetCourseListV1(_PageIndex)
            _PageIndex = _PageIndex + 1;
        } else {
            if (NoMoreData1) {
                fnGetCourseListV2(_PageIndex2);
            }
        }
    }
})

$("#txtVCSearch").bind("propertychange change keyup paste input", function () {
    _PageIndex = 0;
    fnOnTextChangeGetCourseList(this)
});

function fnOnTextChangeGetCourseList(input1) {
    
    $.ajax(
        {
            type: "POST",
            url: '/Comman/GettechnicalCourseListPage',
            data: { PageIndex: _PageIndex, SearchText: $(input1).val() } ,
            success: function (data) { 
                $("#divCourseList").html("");
                $("#divCourseList").html(data.HTMLString);
                _PageIndex = 1;
                if (data.NoMoredata) {
                    NoMoreData = false;
                }

            }
        });
}

function fnGetCourseListV1(Index) {

    $.ajax(
        {
            type: "POST",
            url: '/Comman/GettechnicalCourseListPage',
            data: { PageIndex: Index, SearchText:$("#txtVCSearch").val() },

            success: function (data) {
                //$("#loaderid").html(""); 
                $("#divCourseList").append(data.HTMLString);               
                if (data.NoMoredata) {
                    NoMoreData = false;
                }

            }
        });
}


function fnGetCourseListV2(Index) {
    debugger;
    _PageIndex2 = _PageIndex2 + 1
    $.ajax(
        {
            type: "POST",
            url: 'search/GettechnicalCourseListPage',
            data: { PageIndex: _PageIndex2 },

            success: function (data) {
                //$("#loaderid").html(""); 
                $("#divCourseList").append(data.HTMLString);
               
                if (data.NoMoredata) {
                    NoMoreData1 = false;
                }

            }
        });
}