
var KCModels = KCModels || {};

KCModels.CourseSummaryModel = function (raw) {
    raw = raw || {};

    // Course Level
    this.totalCourseVideos = raw.TotalCourseVideos || 0;
    this.totalAvailableCourseVideos = raw.TotalAvailableCourseVideos || 0;
    this.totalCompletedCourseVideos = raw.TotalCompletedCourseVideos || 0;
    this.totalCourseVideoDuration = raw.TotalCourseVideoDuration || 0;
    this.totalCourseWatchedDuration = raw.TotalCourseWatchedDuration || 0;
    this.totalModules = raw.TotalModules || 0;
    this.completedModules = raw.CompletedModules || 0;

    // Module Level
    this.currentModuleID = raw.CurrentModuleID || 0;
    this.currentModuleTotalVideos = raw.CurrentModuleTotalVideos || 0;
    this.currentModuleCompletedVideos = raw.CurrentModuleCompletedVideos || 0;
    this.currentModuleVideoDuration = raw.CurrentModuleVideoDuration || 0;
    this.currentModuleWatchedDuration = raw.CurrentModuleWatchedDuration || 0;
    this.isCurrentModuleCompleted = !!raw.IsCurrentModuleCompleted;

    // Video Level
    this.currentVideoID = raw.CurrentVideoID || 0;
    this.currentVideoDuration = raw.CurrentVideoDuration || 0;
    this.currentVideoWatchedDuration = raw.CurrentVideoWatchedDuration || 0;
    this.currentVideoLastPosition = raw.CurrentVideoLastPosition || 0;
    this.isCurrentVideoCompleted = !!raw.IsCurrentVideoCompleted;

    return this;
};

var KCVideo = (function ($) {
    'use strict';

    /* ---------------------------
       Config & module-scope vars
       ---------------------------*/
    var cfg = {
        saveIntervalSeconds: 30,
        CompleteVideoGapSeconds: 5,
        selectors: {
            watchBtn: '.kc-watch-btn',
            moduleWatchBtn: '.kc-modulewatch-btn',
            videoPlayer: '#videoPlayer',
            videoSource: '#videoSource',
            videoModalOverlay: '#videoModalOverlay',
            vmClose: '#vm-close',
            kcProgressFill: '#kcProgressFill',
            videoswatched: '#videoswatched',
            watchDuration: '#watchDuration'
        },
        endpoints: {
            saveProgress: '/StudentDetail/SaveVideoProgress',
            getProgress: '/StudentDetail/GetVideoProgress',
            courseSummary: '/StudentDetail/GetCourseSummary'
        },
        antiForgerySelector: 'input[name="__RequestVerificationToken"]'
    };

    var state = {
        isModalOpen: false,
        currentVideoID: null,
        currentVideoPath: null,
        lastSavedSecond: 0,
        isCompleted: false,
        saveTimer: null,
        pendingRequest: null, // for GET-progress / courseSummary
        lastClickedWatchBtn: null
    };

    // helper timers / concurrency
    var seekingTimer = null;    // short-lived debounce for seeking
    var saveRequest = null;     // jqXHR of in-flight save
    var saveLock = false;       // prevents concurrent saves
    var $videoEl = null;        // cached jQuery video element
    var lastSummary = null;     // cache last summary to avoid redundant UI updates

    /* ---------------------------
       Utilities
       ---------------------------*/
    function toInt(v, def) {
        var n = parseInt(v, 10);
        return isNaN(n) ? (def || 0) : n;
    }

    function getAntiForgeryToken() {
        var $el = $(cfg.antiForgerySelector);
        return $el.length ? $el.val() : null;
    }

    function getAntiForgeryHeader() {
        var token = getAntiForgeryToken();
        if (token) {
            return { 'RequestVerificationToken': token };
        }
        // fallback to cookie XSRF-TOKEN (common)
        var match = document.cookie.match(/XSRF-TOKEN=([^;]+)/);
        if (match) return { 'X-XSRF-TOKEN': decodeURIComponent(match[1]) };
        return {};
    }

    function ajaxPostJson(url, payload) {
        return $.ajax({
            url: url,
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(payload)

        });
    }

    function ajaxGet(url, data) {
        return $.ajax({
            url: url,
            method: 'GET',
            data: data,
            dataType: 'json'
        });
    }

    /* ---------------------------
       Server calls: save/get/summary
       ---------------------------*/
    function saveProgressToServer(courseID, clientID, videoID, seconds, completed, isSaveOnly, assignmentId) {
        return ajaxPostJson(cfg.endpoints.saveProgress, {
            courseID: courseID,
            clientID: clientID,
            videoID: videoID,
            watchDuration: Math.floor(seconds),
            isCompleted: !!completed,
            isSaveOnly: !!isSaveOnly,
            assignmentId: assignmentId
        });
    }

    function getProgressFromServer(videoID) {
        if (state.pendingRequest && state.pendingRequest.abort) {
            try { state.pendingRequest.abort(); } catch (e) { /* ignore */ }
            state.pendingRequest = null;
        }

        state.pendingRequest = ajaxGet(cfg.endpoints.getProgress, {
            videoID: videoID,
            clientID: window.KC && window.KC.clientId ? window.KC.clientId : 0
        });

        state.pendingRequest.always(function () {
            state.pendingRequest = null;
        });

        return state.pendingRequest;
    }

    function fetchCourseSummary(videoID, onSuccess, onFail) {
        if (state.pendingRequest && state.pendingRequest.abort) {
            try { state.pendingRequest.abort(); } catch (e) { /* ignore */ }
            state.pendingRequest = null;
        }

        state.pendingRequest = ajaxPostJson(cfg.endpoints.courseSummary, {
            courseId: window.KC.courseId,
            clientId: window.KC.clientId,
            videoId: videoID || 0,
            assignmentId: window.KC.hdnTrainerBatchId
        });

        state.pendingRequest.done(function (res) {
            if (typeof onSuccess === 'function') onSuccess(res);
        }).fail(function (xhr) {
            if (typeof onFail === 'function') onFail(xhr);
            else console.warn('Course summary fetch failed', xhr && xhr.responseText);
        }).always(function () {
            state.pendingRequest = null;
        });

        return state.pendingRequest;
    }

    /* ---------------------------
       UI update helpers
       ---------------------------*/
    function updateButtonText(progress) {

        if (!progress) return;

        var videoId = String(progress.currentVideoID || state.currentVideoID || '');

        if (!videoId) return;

        var selector = cfg.selectors.watchBtn + '[data-video-id="' + videoId + '"]';
        $(selector).each(function () {
            var $b = $(this);
            const lastPos = toInt(progress?.currentVideoLastPosition, 0);
            const videoWatchDuration = toInt(progress?.currentVideoWatchedDuration, 0);
            const isCompleted = !!progress?.isCurrentVideoCompleted;

            const $icon = $b.find("img");
            const $text = $b.find("span");
            let label = "Watch";
            let icon = "/assets/img/watch-icon.svg";

            if (isCompleted && (videoWatchDuration > 0 && lastPos >= videoWatchDuration - cfg.CompleteVideoGapSeconds)) {
                label = "Rewatch";
                icon = "/assets/img/rewatch-icon.svg";
            }
            else if (lastPos > 0) {
                label = "Resume";
                icon = "/assets/img/watch-icon.svg";
            }
            $text.text(label);
            $icon.attr("src", icon).attr("alt", label);
        })

        //Update Icons
        const $clickedBtn = state.lastClickedWatchBtn;
        if (!$clickedBtn || $clickedBtn.length === 0) {
            console.warn("Clicked button not found in state.");
            return;
        }

        const isCurrentVideoCompleted = !!progress?.isCurrentVideoCompleted;


        const $row = $clickedBtn.closest(".video-row");
        if (!$row.length) {
            console.warn("row .video-row not found.");
            return;
        }
        if (isCurrentVideoCompleted) {
            $row.addClass('completed');
        } else {
            $row.removeClass('completed')
        }


        const $tick = $row.find(".kc-tick-icon").first();
        if (!$tick.length) {
            console.warn("Tick icon (.kc-tick-icon) not found.");
            return;
        }

        $tick.attr("src",
            isCurrentVideoCompleted
                ? "/assets/img/Complete.svg"
                : "/assets/img/Incomplete.svg"
        );
    }

    function formatDuration(totalSeconds) {
        var totalMinutes = Math.floor((totalSeconds || 0) / 60);
        var hours = Math.floor(totalMinutes / 60);
        var minutes = totalMinutes % 60;
        if (hours > 0) return minutes > 0 ? hours + ' hr ' + minutes + ' mins' : hours + ' hr';
        return totalMinutes > 0 ? totalMinutes + ' mins' : '0 min';
    }

    function updateWatchDurationUI(progress) {
        if (!progress) return;

        const seconds = progress.totalCourseWatchedDuration || 0;
        const totalSeconds = progress.totalCourseVideoDuration || 0;

        var $card = $(cfg.selectors.watchDuration);
        if (!$card.length) return;
        var watched = formatDuration(seconds);
        var totalwatch = formatDuration(totalSeconds);
        $card.find('.num').text((watched || '0') + ' Watched');
        $card.find('.sub').text((totalwatch || '0') + ' total');
        let percent = totalSeconds > 0 ? (seconds / totalSeconds) * 100 : 0;
        percent = Math.min(100, Math.max(0, percent));
        $card.find('.kc-progress-fill').css('width', percent + '%');
    }

    function updateVideosWatchedUI(progress) {
        if (!progress) return;
        const totalCompletedVideos = toInt(progress?.totalCompletedCourseVideos, 0);
        const total = toInt(progress?.totalAvailableCourseVideos, toInt(window.KC?.totalVideoCount, 0));
        var $card = $(cfg.selectors.videoswatched);
        if (!$card.length) return;
        var str = (totalCompletedVideos === 1) ? ' Video' : ' Videos';
        $card.find('.num').text(totalCompletedVideos + '/' + total);
        $card.find('lable').text(str + ' Watched')
        const percent = total > 0 ? (totalCompletedVideos / total) * 100 : 0;
        const deg = percent * 3.6;
        $card.find('.ring').css(
            'background',
            `conic-gradient(rgba(79, 195, 244, 1) ${deg}deg, rgba(209, 240, 255, 1) 0deg)`
        );
    }

    function updateProgressBarUI(progress) {
        if (!progress) return;
        const totalModule = toInt(progress?.totalModules, 0);
        const totalCompletedModule = toInt(progress?.completedModules, 0);
        const totalVideo = toInt(progress?.totalAvailableCourseVideos, toInt(window.KC?.totalVideoCount, 0));
        const completedVideo = toInt(progress?.totalCompletedCourseVideos, 0);



        var percent = totalVideo > 0 ? Math.round((completedVideo / totalVideo) * 100) : 0;
        percent = Math.max(0, Math.min(100, percent));
        $(cfg.selectors.kcProgressFill).css('width', percent + '%');
        let widthpercent = 0;
        if (percent > 3) {
            widthpercent = percent - 3;
        }
        var safePercent = Math.min(95, widthpercent);
        $('.kc-percent-text').css('left', safePercent + '%');
        $('.kc-percent-text').text(percent + '%');
        if (safePercent > 90) $('.kc-fullpercent-text').hide();

        var moduleWord = "";
        var Totalcount = 0;
        var TotalCompletedCount = 0;
        if (totalModule == 0) {
            moduleWord = totalVideo === 1 ? 'video' : 'videos';
            Totalcount = totalVideo;
            TotalCompletedCount = completedVideo;
        } else {
            moduleWord = totalCompletedModule === 1 ? 'module' : 'modules';
            Totalcount = totalModule;
            TotalCompletedCount = totalCompletedModule;
        }

        var $textDiv = $('.kc-progress-row');
        if (!$textDiv.length) return;
        $textDiv.text(TotalCompletedCount + '/' + Totalcount + ' ' + moduleWord + ' completed');

    }

    function updateModuleUI(summary) {
        const $clickedBtn = state.lastClickedWatchBtn
        if (!$clickedBtn || !$clickedBtn.length) return;
        if (!summary) return;

        const completedVideosInModule = toInt(summary.currentModuleCompletedVideos, 0);
        const totalVideosInModule = toInt(summary.currentModuleTotalVideos, 0);


        let $module = $clickedBtn.closest('.kc-module-parent').find('> .kc-module-row').first();
        if (!$module.length) return;

        var $pill = $module.find('.kc-pill');
        if ($pill.length) {
            $pill.text(completedVideosInModule + " / " + totalVideosInModule + " watched");
        }

        var $watchBtn = $module.find('.kc-watch-btn[data-action="watch"]').first();
        if ($watchBtn.length) {
            const totaldurationInModule = toInt(summary.currentModuleVideoDuration, 0);
            const watcheddurationInModule = toInt(summary.currentModuleWatchedDuration, 0);
            const $icon = $watchBtn.find("img");
            const $text = $watchBtn.find("span");
            var currentText = ($watchBtn.text() || "").trim().toLowerCase();
            if (totaldurationInModule > 0 && watcheddurationInModule >= totaldurationInModule) {
                $icon.attr("src", "/assets/img/rewatch-icon.svg")
                    .attr("alt", "Rewatch");
                $text.text("Rewatch");
            }
            else if (watcheddurationInModule > 1 && currentText !== "Resume") {
                $icon.attr("src", "/assets/img/watch-icon.svg")
                    .attr("alt", "Resume");
                $text.text("Resume");
            }
        }
    }

    function trySaveProgress(forceCompleted, explicitVideoId, IsSaveOnly = true) {
        var vid = explicitVideoId || state.currentVideoID;
        if (!vid) {
            var d = $.Deferred(); d.reject(); return d.promise();
        }

        var videoDom = document.querySelector(cfg.selectors.videoPlayer);
        var currentSec = state.lastSavedSecond || 0;
        if (videoDom) {
            try { currentSec = Math.floor(videoDom.currentTime || 0); } catch (e) { currentSec = state.lastSavedSecond || 0; }
        }

        var completedFlag = !!forceCompleted || !!state.isCompleted || false;

        // Avoid saving repeatedly for the same second unless completed
        if (!completedFlag && currentSec === state.lastSavedSecond) {
            var d2 = $.Deferred(); d2.resolve(); return d2.promise();
        }

        state.lastSavedSecond = currentSec;

        // Abort previous in-flight save (we prefer final save to win)
        if (saveRequest && saveRequest.abort) {
            try { saveRequest.abort(); } catch (e) { /* ignore */ }
            saveRequest = null;
        }

        // If another save is currently in progress (just started), skip to avoid piling up.
        if (saveLock) {
            var d3 = $.Deferred(); d3.resolve(); return d3.promise();
        }

        saveLock = true;
        saveRequest = saveProgressToServer(window.KC.courseId, window.KC.clientId, vid, currentSec, completedFlag, IsSaveOnly, window.KC.hdnTrainerBatchId)
            .done(function (res) {
            })
            .fail(function (xhr) {
                // optional: handle retries or logging here
                // console.warn('save failed', xhr && xhr.responseText);
            })
            .always(function () {
                saveLock = false;
                saveRequest = null;
            });

        return saveRequest;
    }


    // Periodic saves while playing
    function startPeriodicSave() {
        if (state.saveTimer) return;
        state.saveTimer = setInterval(function () {
            trySaveProgress(false, state.currentVideoID).fail(function () { /* ignore */ });
        }, cfg.saveIntervalSeconds * 1000);
    }

    function stopPeriodicSave() {
        if (state.saveTimer) {
            clearInterval(state.saveTimer);
            state.saveTimer = null;
        }
    }

    /* ---------------------------
       Modal show/hide and lifecycle
       ---------------------------*/
    function showVideoModal() {
        state.isModalOpen = true;
        $(cfg.selectors.videoModalOverlay).removeClass('hidden');
        document.documentElement.style.overflow = 'hidden';
        // focus the player for accessibility
        try { $videoEl && $videoEl.focus(); } catch (e) { /* ignore */ }
    }

    function clearStateAfterHide() {
        state.currentVideoID = null;
        state.currentVideoPath = null;
        state.lastSavedSecond = 0;
        state.isCompleted = false;
        // keep lastClickedWatchBtn for focus return
        state.lastClickedWatchBtn = null;
    }

    function hideVideoModal() {
        // Cancel any pending seeking debounce
        if (seekingTimer) {
            clearTimeout(seekingTimer);
            seekingTimer = null;
        }

        // Compute near-end heuristic
        var v = document.querySelector(cfg.selectors.videoPlayer);
        var nearEnd = false;
        try {
            if (v && v.duration) {
                var cur = Math.floor(v.currentTime || 0);
                var dur = Math.floor(v.duration || 0);
                if (dur > 0 && (dur - cur) <= cfg.CompleteVideoGapSeconds) nearEnd = true;
            }
        } catch (e) { /* ignore */ }

        var completedFlag = !!state.isCompleted || nearEnd;

        // Final authoritative save (this aborts previous saveRequests inside trySaveProgress)
        var savePromise = trySaveProgress(completedFlag, state.currentVideoID, false);

        // Close UI now
        state.isModalOpen = false;
        $(cfg.selectors.videoModalOverlay).addClass('hidden');
        document.documentElement.style.overflow = '';

        // Pause & stop video
        if (v) {
            try { v.pause(); } catch (e) { /* ignore */ }
            try { v.removeAttribute('src'); v.load(); } catch (e) { /* ignore */ }
        }

        // Abort any pending GET
        if (state.pendingRequest && state.pendingRequest.abort) {
            try { state.pendingRequest.abort(); } catch (e) { /* ignore */ }
            state.pendingRequest = null;
        }

        // Stop periodic saves
        stopPeriodicSave();

        // Update UI after save completes (or immediately if no save)
        if (savePromise && savePromise.done) {
            savePromise.done(function (rawsummary) {
                try {
                    if (!rawsummary) {
                        return;
                    }
                    var summary = (rawsummary instanceof KCModels.CourseSummaryModel) ? rawsummary : new KCModels.CourseSummaryModel(rawsummary);
                    updateButtonText(summary);
                    updateWatchDurationUI(summary);
                    updateVideosWatchedUI(summary);
                    updateProgressBarUI(summary);
                    updateModuleUI(summary);
                } catch (err) { console.warn('Error updating UI after save', err); }
            }).always(function () {
                clearStateAfterHide();
            });
        } else {
            clearStateAfterHide();
        }
    }

    /* ---------------------------
       Event handlers
       ---------------------------*/
    function onModuleWatchButtonClick(e) {
        e.preventDefault();
        e.stopPropagation();
        const $btn = $(this);
        const actionText = $.trim($btn.text()).toLowerCase();

        const $module = $btn.closest('.kc-module-parent');
        const $videos = $module.find('.video-row');

        if (!$videos.length) return;

        let $targetVideo;

        if (actionText === 'resume') {
            // pick LAST resumed video in this module
            $targetVideo = $videos.filter('.resume').last();

            // fallback 1: first not completed
            if (!$targetVideo.length) {
                $targetVideo = $videos.not('.completed').first();
            }

            // fallback 2: first video
            if (!$targetVideo.length) {
                $targetVideo = $videos.first();
            }
        }
        else {
            // Watch / Rewatch
            $targetVideo = $videos.first();
        }
        if ($targetVideo && $targetVideo.length) {

            $targetVideo.find('.kc-watch-btn').first().trigger('click');
        }


    }
    function onWatchButtonClick(ev) {
        ev.preventDefault();
        ev.stopPropagation();
        var $btn = $(this);
        state.lastClickedWatchBtn = $btn;
        state.currentVideoPath = $btn.data('path');
        state.currentVideoID = $btn.data('video-id'); // support both
        if (!state.currentVideoID) {
            console.warn('No video id on watch button');
            return;
        }



        var courseName = $btn.data('topic-name') || $btn.data('course-name') || '';
        var moduleName = $btn.data('module-name') || '';

        $('#vmCourseName').text(courseName);
        $('#vmModuleName').text(moduleName);

        var base = (window.KC && window.KC.baseUrl) ? window.KC.baseUrl.replace(/\/$/, '') : '';
        var videoUrl = base + '/StudentDetail/PlayPath?path=' + encodeURIComponent(state.currentVideoPath || '');

        $(cfg.selectors.videoSource).attr('src', videoUrl);
        var videoDom = document.querySelector(cfg.selectors.videoPlayer);
        if (!videoDom) {
            console.error('Video element not found:', cfg.selectors.videoPlayer);
            return;
        }

        showVideoModal();

        // Request saved progress, then seek/play
        var pending = getProgressFromServer(state.currentVideoID);
        pending.done(function (resp) {
            if (!state.isModalOpen) return;
            var progress = resp || { LastClosedPosition: 0, isCompleted: false };

            $(videoDom).one('loadedmetadata', function () {
                if (!state.isModalOpen) return;
                var dur = videoDom.duration || 0;
                var start = Math.min(progress.LastClosedPosition || 0, Math.max(0, dur - 1));
                try { videoDom.currentTime = start; } catch (e) { /* ignore */ }
                state.lastSavedSecond = Math.floor(start);
                if (!state.isModalOpen) return;
                videoDom.play().catch(function () { /* play blocked - user gesture required */ });
                startPeriodicSave();
            });

            try { videoDom.load(); } catch (e) { /* ignore */ }
        }).fail(function (xhr, statusText) {
            if (statusText === 'abort') {
                console.log('getProgress aborted');
            } else {
                console.warn('Failed to get progress', xhr && xhr.responseText);
                try { videoDom.load(); videoDom.play().catch(function () { }); startPeriodicSave(); } catch (e) { /* ignore */ }
            }
        });
    }

    function attachEventHandlers() {
        // cache selectors
        $videoEl = $(cfg.selectors.videoPlayer);

        // delegated watch button
        $(document).off('click.kcWatch').on('click.kcWatch', cfg.selectors.watchBtn, onWatchButtonClick);

        $(document).off('click.kcModuleWatch').on('click.ModulekcWatch', cfg.selectors.moduleWatchBtn, onModuleWatchButtonClick);

        // modal close
        $(document).off('click.kcModalClose').on('click.kcModalClose', cfg.selectors.vmClose, function (e) {
            e.preventDefault();
            hideVideoModal();
        });

        // click outside overlay to close
        $(document).off('click.kcOverlay').on('click.kcOverlay', cfg.selectors.videoModalOverlay, function (e) {
            if (e.target === this) hideVideoModal();
        });

        // Video events: name-spaced to allow destroy
        $videoEl.off('.kcVideoEvents');

        // seeking -> debounce + detect near-end
        $videoEl.on('seeking.kcVideoEvents', function () {
            stopPeriodicSave();

            if (seekingTimer) clearTimeout(seekingTimer);

            var videoDom = this;
            seekingTimer = setTimeout(function () {
                seekingTimer = null;
                try {
                    if (videoDom.duration && ((videoDom.duration - videoDom.currentTime) <= cfg.CompleteVideoGapSeconds)) {
                        state.isCompleted = true;
                        trySaveProgress(true, state.currentVideoID);
                    } else {
                        trySaveProgress(false, state.currentVideoID);
                    }
                } catch (e) {
                    trySaveProgress(false, state.currentVideoID);
                }
            }, 300);
        });

        // pause -> cancel seeking debounce, one immediate save, stop periodic saves
        $videoEl.on('pause.kcVideoEvents', function () {
            if (seekingTimer) {
                clearTimeout(seekingTimer);
                seekingTimer = null;
            }
            trySaveProgress(false, state.currentVideoID).always(function () { /* ignore */ });
            stopPeriodicSave();
        });

        // play -> start periodic saves
        $videoEl.on('play.kcVideoEvents playing.kcVideoEvents', function () {
            startPeriodicSave();
        });

        // ended -> mark completed and final save
        $videoEl.on('ended.kcVideoEvents', function () {
            state.isCompleted = true;
            trySaveProgress(true, state.currentVideoID).always(function () {
                stopPeriodicSave();
            });
        });

        // keyboard ESC to close
        $(document).off('keydown.kcEsc').on('keydown.kcEsc', function (e) {
            if (e.key === 'Escape' || e.key === 'Esc' || e.keyCode === 27) {
                if (state.isModalOpen) hideVideoModal();
            }
        });

        // module toggle
        $(document).off('click.kcToggle').on('click.kcToggle', '[data-action="toggle"]', function (ev) {
            if ($(ev.target).closest('.kc-watch-btn').length) return;

            var $moduleParent = $(this).closest('.kc-module-parent');
            if (!$moduleParent || !$moduleParent.length) return;
            var $children = $moduleParent.find('.kc-module-children').first();
            if (!$children || !$children.length) return;
            var visible = $children.is(':visible');
            var $row = $moduleParent.find('.kc-module-row').first();

            if (visible) {
                $children.slideUp(180);
                //$moduleParent.find('.kc-chev').text('▾');
                $row.removeClass('open');
                $moduleParent.removeClass('kc-module-margin');
            } else {
                $children.slideDown(180);
                //$moduleParent.find('.kc-chev').text('▴');
                $row.addClass('open');
                $moduleParent.addClass('kc-module-margin');
            }
        });

        // prevent context menu on video (optional; weak DRM)
        $(document).off('contextmenu.kcVideo').on('contextmenu.kcVideo', cfg.selectors.videoPlayer, function (e) {
            e.preventDefault();
        });

        // visibilitychange: pause & save when tab hidden
        document.addEventListener('visibilitychange', function () {
            if (document.hidden && state.isModalOpen) {
                var vdom = document.querySelector(cfg.selectors.videoPlayer);
                if (vdom && !vdom.paused) {
                    try { vdom.pause(); } catch (e) { /* ignore */ }
                }
                trySaveProgress(false, state.currentVideoID);
            }
        });

        // beforeunload: try to save with sendBeacon or fallback
        window.addEventListener('beforeunload', function () {
            if (state.currentVideoID && (state.lastSavedSecond > 0)) {
                if (navigator.sendBeacon) {
                    try {
                        var payload = JSON.stringify({
                            courseID: window.KC.courseId,
                            clientID: window.KC.clientId,
                            videoID: state.currentVideoID,
                            watchDuration: state.lastSavedSecond,
                            isCompleted: !!state.isCompleted
                        });
                        navigator.sendBeacon(cfg.endpoints.saveProgress, payload);
                    } catch (e) {
                        // fallback to synchronous attempt (best-effort)
                        trySaveProgress(false, state.currentVideoID);
                    }
                } else {
                    trySaveProgress(false, state.currentVideoID);
                }
            }
        });
    }

    /* ---------------------------
       Rendering & init helpers
       ---------------------------*/
    function renderCourseSummary(raw) {
        if (!raw) return;
        try {
            var summary = (raw instanceof KCModels.CourseSummaryModel) ? raw : new KCModels.CourseSummaryModel(raw);
            // avoid UI churn if nothing changed

            updateWatchDurationUI(summary);
            updateVideosWatchedUI(summary);
            updateProgressBarUI(summary);

        } catch (e) {
            console.warn('Error rendering course summary', e);
        }
    }

    function loadCourseSummaryOnPageLoad() {
        if (!window.KC || !window.KC.courseId || !window.KC.clientId) return;
        fetchCourseSummary(0, function (res) {
            renderCourseSummary(res);
        }, function () {
            console.warn('Failed to load course summary at page load');
        });
    }

    /* ---------------------------
       Public API: init + destroy
       ---------------------------*/
    function init(userCfg) {
        if (userCfg && typeof userCfg === 'object') {
            $.extend(true, cfg, userCfg);
        }

        if (!window.KC || !window.KC.courseId || !window.KC.clientId) {
            console.warn('KCVideo: window.KC not found or missing ids. Provide courseId and clientId.');
        }

        attachEventHandlers();

        $(document).ready(function () {
            loadCourseSummaryOnPageLoad();
        });

        return {
            saveNow: function () { return trySaveProgress(false, state.currentVideoID); },
            hideModal: hideVideoModal,
            showModal: showVideoModal,
            fetchSummary: fetchCourseSummary,
            destroy: function () {
                // unbind namespaced events & clear timers
                $(document).off('.kcWatch .kcModalClose .kcOverlay .kcEsc .kcToggle .kcVideo');
                $(cfg.selectors.videoPlayer).off('.kcVideoEvents');
                if (state.saveTimer) { clearInterval(state.saveTimer); state.saveTimer = null; }
                if (seekingTimer) { clearTimeout(seekingTimer); seekingTimer = null; }
                if (saveRequest && saveRequest.abort) { try { saveRequest.abort(); } catch (e) { } saveRequest = null; }
                if (state.pendingRequest && state.pendingRequest.abort) { try { state.pendingRequest.abort(); } catch (e) { } state.pendingRequest = null; }
                // remove visibilitychange & beforeunload handlers (best-effort: cannot remove anonymous listener above)
                // If needed, store references to the functions and remove explicitly.
            },
            config: cfg
        };
    }

    // auto-init if window.KC exists
    $(function () {
        try {
            if (window.KC && window.KC.courseId && window.KC.clientId) {
                init();
            }
        } catch (e) { /* ignore init errors */ }
    });

    return { init: init };

})(jQuery);

