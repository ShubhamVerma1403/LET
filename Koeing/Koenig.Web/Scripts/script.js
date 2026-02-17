var player,
    time_update_interval = 0;

var VdeoURl = "";

function onPlayerStateChange(event) {

    if (event.data == YT.PlayerState.PLAYING) {
        event.target.setPlaybackQuality('hd720');  // <-- WORKS!
    }
}
function updateTimerDisplay() {
    var url = player.getVideoUrl();
    var vid = url.split('v=')[1];
    if (VdeoURl != vid) {
        VdeoURl = vid
        AddViewCount(url);
    }
    $('#current-time').text(formatTime(player.getCurrentTime()));
    $('#duration').text(formatTime(player.getDuration()));

}
function updateProgressBar() {
    // Update the value of our progress bar accordingly.
    $('#progress-bar').val((player.getCurrentTime() / player.getDuration()) * 100);
}
$('#progress-bar').on('mouseup touchend', function (e) {

    // Calculate the new time for the video.
    // new time in seconds = total duration in seconds * ( value of range input / 100 )
    var newTime = player.getDuration() * (e.target.value / 100);

    // Skip video to new time.
    player.seekTo(newTime);

});
$('#play').on('click', function () {
    player.playVideo();

});
$('#pause').on('click', function () {
    player.pauseVideo();
});
$('#mute-toggle').on('click', function () {

    var mute_toggle = $(this);

    if (player.isMuted()) {
        player.unMute();
        mute_toggle.text('volume_up');
    }
    else {
        player.mute();
        mute_toggle.text('volume_off');
    }
});
$('#volume-input').on('change', function () {
    player.setVolume($(this).val());
});
$('#speed').on('change', function () {

    player.setPlaybackRate($(this).val());
});
$('#quality').on('change', function () {

    player.setPlaybackQuality($(this).val());

});
$('#next').on('click', function () {
    player.nextVideo()
});
$('#prev').on('click', function () {
    player.previousVideo()
});
$('.thumbnail').on('click', function () {

    var url = $(this).attr('data-video-id');

    player.cueVideoById(url);

});
function formatTime(time) {
    time = Math.round(time);

    var minutes = Math.floor(time / 60),
        seconds = time - minutes * 60;

    seconds = seconds < 10 ? '0' + seconds : seconds;

    return minutes + ":" + seconds;
}
$('pre code').each(function (i, block) {
    hljs.highlightBlock(block);

});

async function AddViewCount(prm) {
    var vid = prm.split('v=')[1];
    var url = $("#VideoURL").val();
    var StringFystring = JSON.stringify({
        View: 1, VideoURL: url, vid: vid, CourseId: $("#CourseId").val()});
    $.ajax({
        url: "/Student/AddViewCount",
        type: 'POST',
        data: StringFystring,
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: true,
        success: function (data) {           
            if (data.IsStatus) {
                $("#YoutubeURL").val(data.url);
            }             
            //else {
            //    alert(data.Message);
            //}
        },
        error: function (ms) {
            alert("Something goes wrong, please try again later");
        }
    });


    //alert(vid);

    //var url1 = url.split(',');
    //debugger;
    //let a = ["foo", "fool", "cool", "god"];
    //var term = 'oo'; // search term (regex pattern)
    //var search = new RegExp(term, 'i'); // prepare a regex object
    //let b = url1.filter(item => search.test(vid));
    //console.log(b); // ["foo","fool","cool"]
}