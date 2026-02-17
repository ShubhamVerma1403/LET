var controller = "AllCourse";
var Clist = ['india', 'mexico', 'africa'];
var i1 = 0;
var _CourseId;
var columns = null;
var _Cuurencyload;

columns =
    [
        {
            'data': "Id",
            'title': "Id",
            'visible': false
        },
        {
            'data': "CourseUrl",
            'title': "Course Url",
            'visible': false
        },
        {
            'data': "Ctype",
            'title': "Ctype",
            'visible': false
        },
        {
            "data": "SNo",
            'title': "Sr No",
            'sortable': false,
        },

        {
            "data": "CoursesCertifications",
            'title': "Courses/Certifications",
        },
        {
            "data": "ExamCode",
            'title': "Exam Code",
        },
        {
            "data": "CourseContents",
            'title': "Course Contents",
            'sortable': false,
        },
        {
            "data": "Duration",
            'title': "Duration",
        },
        //{
        //    "data": "Fee",
        //    'title': "Fee*<select id='CurrencyId' onchange = 'ChangeCurrency(this)'></select>",
        //    'sortable': false,
        //},
        //{
        //    "data": "Dates",
        //    'title': "Dates",
        //},
        {
            'data': null,
            //'title': "Flexible 1-on-1 Dates",
            'title': '',
            'width': "95px",
            'class': "text-center",
            'sortable': false,
            'defaultContent':
                //'<div><button type="button" class="edit btn btn-warning btn-sm" >Enquire Now</button></div>'
                '<div><button type="button" class="edit btn btn-warning btn-sm" >More Details</button></div>'
        }

    ];

var dataTable = new KoenigDataTable(controller, columns, 20);

$(document).ready(function () {

    dataTable.EditRecord = function (row, data) {
        window.location.href = "/" + data.CourseUrl;

    }

    dataTable.KeyValue1 = Country;
    dataTable.KeyValue8 = "IsILT";
    dataTable.Create();
    //GetCurrency()
    
     
})
function ChangeCurrency(input) {
    dataTable.KeyValue1 = Country;
    dataTable.KeyValue2 = $(input).val();   
    dataTable.KeyValue8 = "IsILT";
    $('#Currency').val($(input).val());
    ChangeCurrencyalert($(input).val());
    dataTable.ReloadTable();
}
 


function GetCurrency() {
    $.ajax({
        type: "GET",
        url: '/Course/GetCurrency',
        data: { country: Country },
        success: function (data) {
            $.each(data.Currency, function (i, item) {

                $('#CurrencyId').append($('<option/>', {
                    value: item.Value,
                    text: item.Text
                }));
            });
            $('#CurrencyId').val(data.csymbol);
            $('#Currency').val(data.csymbol);
            _Cuurencyload = data.csymbol;

        }
        , error: function (data) {
            console.log(data)

        }
    });
}

 