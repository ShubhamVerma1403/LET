$(document).ready(function () {
    $("#prime").click(function () {
        debugger
        commonLOG('Veeru chat option clicked','Veeru chat option clicked', 'LET')
        var message = "<span class='chat_msg_item chat_msg_item_admin' style='font-family: GTWalsheimPro-Regular !important;'><div class='chat_avatar'><img src='https://rms.koenig-solutions.com/images/robot-icon.png' /></div>Hi! I'm Veeru How can I help you? 👋</span>";

        $('#chat_first_screen').html(message);

       // message = "<span class='chat_msg_item chat_msg_item_admin' style='font-family: GTWalsheimPro-Regular !important;'><div class='chat_avatar'><img src='https://rms.koenig-solutions.com/images/robot-icon.png' /></div>Can click on 🛈 icon to view commands.</span>";

        //$('#chat_first_screen').append(message);

        toggleFab();


        // Re-enable textarea
        var chatBox = document.getElementById("chatSend");
        if (chatBox) {
            chatBox.disabled = false;
        }



        // Re-enable send button
        var sendBtn = document.getElementById("fab_send");
        if (sendBtn) {
            sendBtn.style.pointerEvents = "auto";
            sendBtn.style.opacity = "1";
        }

        $('#chatSend').focus();
        //document.getElementById("chatSend").disabled = false;
        //document.getElementById("fab_send").style.pointerEvents = "auto"

    });

    var input = document.getElementById("chatSend");
    input.addEventListener("keypress", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
            $("#fab_send").click();
        }
    });
    $("#fab_send").click(function () {
        debugger
        var textmessage = $('#chatSend').val();
        var message = "<span class='chat_msg_item chat_msg_item_user'>" + textmessage + "</span>";
        $('#chat_first_screen').append(message);
        $('#chatSend').val('');

        // Disable the button to prevent multiple clicks


        getcommandchatdata(textmessage);

    });

 


});

function ExpandChatWindow() {
    var expandButton = document.getElementById("expandButton");
    var chatConverseInitialHeight = "390px";
    var originalWidth = "400px";
    const chatWidths = document.getElementById('chatWidth');
    const fullscreenWithfilt = document.getElementById('fullscreenWith');
    const fullscreenWithmg = document.getElementById('fullscreenWithmsg');
    var chatElements = document.getElementsByClassName("chat");
    var chatConverseElements = document.getElementsByClassName("chat_converse");
    var chatTextarea = document.getElementsByClassName("fab_field");

    if (chatElements.length > 0) {
        if (chatElements[0].classList.contains("expanded")) {
            chatElements[0].classList.remove("expanded");
            chatElements[0].style.position = "relative";
            chatElements[0].style.minHeight = "auto";
            chatElements[0].style.width = originalWidth;
            chatElements[0].style.height = "auto";
            chatConverseElements[0].style.height = chatConverseInitialHeight;
            chatTextarea[0].style.position = "static";
            chatWidths.classList.remove('wdth');
            fullscreenWithfilt.style.width = '35%';
            fullscreenWithmg.style.width = '65%';
            chatWidths.style.backgroundSize = "8%";
        } else {
            chatElements[0].classList.add("expanded");
            chatElements[0].style.position = "fixed";
            chatElements[0].style.left = "0";
            chatElements[0].style.top = "0";
            chatElements[0].style.width = "100%";
            chatElements[0].style.zIndex = "9999";
            chatElements[0].style.height = "100vh";
            chatElements[0].style.minHeight = "100%";
            chatConverseElements[0].style.height = "75%";
            chatTextarea[0].style.position = "absolute";
            chatTextarea[0].style.zIndex = "99999999";
            chatWidths.classList.add('wdth');
            chatTextarea[0].style.bottom = "0px";
            fullscreenWithfilt.style.width = '15%';
            fullscreenWithmg.style.width = '85%';
            chatWidths.style.backgroundSize = "3%";
        }
    }
    if (expandButton.classList.contains("fa-expand")) {
        expandButton.classList.remove("fa-expand");
        expandButton.classList.add("fa-compress"); 
    } else {
        expandButton.classList.add("fa-expand");
        expandButton.classList.remove("fa-compress");
    }


    if (window.innerWidth < 768) {
        originalWidth = "100%";
        fullscreenWithfilt.style.width = '35%';
        fullscreenWithmg.style.width = '65%';
        chatWidths.style.backgroundSize = "8%";
    }

}


function toggleFab() {
    $(".prime").toggleClass("zmdi-comment-outline");
    $(".prime").toggleClass("zmdi-close");
    $(".prime").toggleClass("is-active");
    $(".prime").toggleClass("is-visible");
    $("#prime").toggleClass("is-float");
    $(".chat").toggleClass("is-visible");
    $(".actual-chat").toggleClass("is-visible");
    $("#prime i.fa-message").toggle();  
    $("#prime i.fa-xmark").toggle();   

    if ($(".fa-xmark").is(":visible")) {
        $(".actual-chat").show();
    } else {
        if ($("#hdnMode").val() == "1" || $("#hdnMode").val() == "2" || $("#hdnMode").val() == "3") {
            $(".actual-chat").hide();
        }
        
    }
}

function getcommandchatdata(textmessage, isRetry = false) {
    try {


        if (!textmessage || textmessage.trim() === "") {

            return;
        }

        //  Trigger mention notification before sending to chatbot
        //notifyMentionedUsersIfAny(textmessage);


        // Disable textarea
        var chatBox = document.getElementById("chatSend");
        if (chatBox) {
            chatBox.disabled = true;
        }

        // Disable send button
        var sendBtn = document.getElementById("fab_send");
        if (sendBtn) {
            sendBtn.style.pointerEvents = "none";
            sendBtn.style.opacity = "0.5";
        }
        document.getElementById("chatSend").disabled = true;
        document.getElementById("fab_send").style.pointerEvents = "none";

        // Get selected assistant_id from the dropdown option's ID
        var selectedAssistantId = $(".filterSelect option:selected").val();
        var assistantName = $(".filterSelect").text();


        var emailPattern = /fun_Send_email:-?\d+/;

        // Determine loading message based on text content
        var loadingText = emailPattern.test(textmessage) ? "Sending..." : "Generating...";


        // Show loading or typing animation
        var loadingMessage = "<span class='chat_msg_item chat_msg_item_admin' style='font-family: GTWalsheimPro-Regular !important;'>"

            + "<i class='fa-solid fa-spinner fa-spin spininf'></i> " + loadingText + "</span>";

        console.log($('#hdnStdIdAll').val(), textmessage, selectedAssistantId, assistantName);

        $(loadingMessage).appendTo('#chat_first_screen');

        // AJAX request to server method
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/StudentDetail/Chatbot_intell",
            data: JSON.stringify({
                userid: $('#hdnStdIdAll').val(),
                bot_command: textmessage,
                assistant_id: selectedAssistantId,
                assistantName: assistantName,
                assignmentid: $('#hdnTrainerBatchId').val() != undefined ? $('#hdnTrainerBatchId').val() : '',
                mentionCount: 0

            }),
           // dataType: "json",
            success: function (data) {
                // Remove loading message
                $('.chat_msg_item_admin:contains("Generating...")').remove();
                $('.chat_msg_item_admin:contains("Sending...")').remove();

                // Add robot avatar and message
                var usermessage2 = data;
                $(usermessage2).appendTo('#chat_first_screen');

                // Re-enable textarea
                var chatBox = document.getElementById("chatSend");
                if (chatBox) {
                    chatBox.disabled = false;
                }



                // Re-enable send button
                var sendBtn = document.getElementById("fab_send");
                if (sendBtn) {
                    sendBtn.style.pointerEvents = "auto";
                    sendBtn.style.opacity = "1";
                }

            },
            error: function (result) {
                // Remove loading message on error

                if (!isRetry) {
                    getcommandchatdata(textmessage, true);
                }
                $('.chat_msg_item_admin:contains("Generating...")').remove();
                $('.chat_msg_item_admin:contains("Sending...")').remove();

                // Re-enable textarea
                var chatBox = document.getElementById("chatSend");
                if (chatBox) {
                    chatBox.disabled = false;
                }



                // Re-enable send button
                var sendBtn = document.getElementById("fab_send");
                if (sendBtn) {
                    sendBtn.style.pointerEvents = "auto";
                    sendBtn.style.opacity = "1";
                }
            }
        });
    } catch (exc) {
        // Retry once if not already retried
        if (!isRetry) {
            getcommandchatdata(textmessage, true);
        }

    }

    $("#chat_first_screen").scrollTop($("#chat_first_screen")[0].scrollHeight);
}

function notifyMentionedUsersIfAny(messageText) {
    const mentionedData = Object.entries(mentionedUsers).map(([name, data]) => {
        const { email, endIndex } = data;

        let personalMessage = "";
        if (endIndex != null && endIndex < messageText.length) {
            personalMessage = messageText.substring(endIndex).trim();
        }

        return {
            name,
            email,
            message: personalMessage
        };
    });

    if (mentionedData.length === 0) {
        validMentionCount = 0;
        return;
    }


    $.ajax({
        url: '/StudentDetail/NotifyMentioneedUsersWithEmail',
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: false,
        data: JSON.stringify({
            mentionedUsers: mentionedData,
            userid: $('#hdnStdIdAll').val()
        }),
        success: function (res) {

            const response = res.d ? JSON.parse(res.d) : {};
            if (response.status === "success") {
                validMentionCount = response.validCount || 0;
            } else {
                validMentionCount = response.validCount || 0;  // fallback still needed
            }
        }

    });

    // ✅ Clear mentions after use
    mentionedUsers = {};
}


