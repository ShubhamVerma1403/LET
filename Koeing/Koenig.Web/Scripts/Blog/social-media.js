
    window.fbAsyncInit = function () {
        FB.init({
            appId: '343416350116371',
            autoLogAppEvents: true,
            xfbml: true,
            version: 'v8.0'
        });
    };



    function ShareViaFacebook() {
        FB.ui({
            method: 'share',
            href: window.location.href
        }, function (response) { });
    }
    function ShareViaLinkedIn() {
        myPopup('https://www.linkedin.com/shareArticle?mini=true&url=' + window.location.href, 'web', 550, 450);
    }
    function ShareViaTwitter() {
        myPopup('https://twitter.com/intent/tweet?url=' + window.location.href, 'web', 550, 450);
    }

        function myPopup(myURL, title, myWidth, myHeight) {
        var left = (screen.width - myWidth) / 2;
        var top = (screen.height - myHeight) / 4;
        var myWindow = window.open(myURL, title, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + myWidth + ', height=' + myHeight + ', top=' + top + ', left=' + left);
}

   //var link = document.getElementById('shareOnEmail');
   // link.onclick = function () {
   //     this.href = "mailto:?subject=FYI&body=";
   //     this.href += getBody();
   // };

    function getBody() {
        return 'Hi,%0D%0AVisit the following to get more information:%0D%0A' + window.location.href;
    }



