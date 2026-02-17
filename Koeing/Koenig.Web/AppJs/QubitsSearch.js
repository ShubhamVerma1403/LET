
//$(document).ready(function () {
//    $("#txtqubitsSearch").autocomplete({
//        delay: 0,
//        source: function (request, response) {
//            $.ajax({
//                url: "/Comman/SearchQubitsResult",
//                type: "POST",
//                dataType: "json",
//                data: { prefix: request.term, VID: 1 },
//                success: function (data) {
//                    $("#tag").val($("#txtqubitsSearch").val());
//                    response($.map(data, function (item) {
//                        return { label: item.Question, value: item.Question };
//                    }))

//                }
//            })
//        },
//        select: function (e, i) {
//           /* $("#txtqubitsSearch").val($("#tag").val());*/
//             $("#txtqubitsSearch").val(i.item.label)
//             $("#tag").val(i.item.label)
//            return false;
//        },
//        minLength: 0
//    })
//    //.focus(function () {
//    //    $(this).data("uiAutocomplete").search($(this).val());
//    //});

//});

//function qubitsSearch(i) {
//    $("#txtqubitsSearch").val("");
//    $("#tag").val("");
//    if ($(i).val() == 1) {
//        $("#txtqubitsSearch").hide();
//        $("#tag").show();
//    } else {
//        $("#txtqubitsSearch").show();
//        $("#tag").hide();
//    }
//}

function InsertSearchTrack(_tag, _SelectType, _type, _QuestionId) {
    $.ajax({
        url: "/Comman/InsertSearchTrack",
        type: "POST",
        dataType: "json",
        data: { tag: _tag, SelectType: _SelectType, type: _type, QuestionId: _QuestionId },
        success: function (data) {
        }
    })
}