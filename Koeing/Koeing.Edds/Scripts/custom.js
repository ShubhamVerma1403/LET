 
 $(window).bind('load', function () {
                                        var bodyWidth = jQuery(document).width();
                                        if (bodyWidth < 768) {
                                            var $j = jQuery.noConflict();
                                            $j(document).click(function (event) {
                                                $j('header nav ul').slideUp();
                                            });
                                            $j('header nav').click(function (e) {
                                                e.stopPropagation();
                                            });
                                        } else { }
                                    });
                                    jQuery(document).ready(function ($) {
                                        (function ($) {
                                            $(function () {
                                                $('.mobile_nav').click(function () {
                                                    $('header nav ul').toggle(300);
                                                    return false;
                                                });
                                                var frames = document.getElementsByTagName("iframe");
                                                for (var i = 0; i < frames.length; i++) {
                                                    src = frames[i].src;
                                                    if (src.indexOf('embed') != -1) {
                                                        if (src.indexOf('?') != -1) {
                                                            frames[i].src += "&wmode=transparent";
                                                        } else {
                                                            frames[i].src += "?wmode=transparent";
                                                        }
                                                    }
                                                }
                                            });
                                            $('.crossapp').click(function (e) {
                                                $('.appdownload').addClass('apphide');
                                                $('.banner_container').css('margin-top', '0');
                                                $('header').css('top', '7px');
                                            });
                                        })(jQuery);
                                    });
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 (function () {
                                        $('<i id="back-to-top"></i>').appendTo($('body'));
                                        $(window).scroll(function () {
                                            if ($(this).scrollTop() != 0) {
                                                $('#back-to-top').fadeIn();
                                            } else {
                                                $('#back-to-top').fadeOut();
                                            }
                                        });
                                        $('#back-to-top').click(function () {
                                            $('body,html').animate({
                                                scrollTop: 0
                                            }, 600);
                                        });
                                        $('#mainhome').click(function () {
                                            $('body,html').animate({
                                                scrollTop: 0
                                            }, 600);
                                        });
                                    })();
									
									
									
									
									
									
									
									
									function onlyAlphabets(e, t) {
                        try {
                            if (window.event) {
                                var charCode = window.event.keyCode;
                            } else if (e) {
                                var charCode = e.which;
                            } else {
                                return true;
                            }
                            if ((charCode > 32 && charCode < 65) || (charCode > 90 && charCode < 97)) return false;
                            else return true;
                        } catch (err) {
                            alert(err.Description);
                        }
                    }

                    function onlyAlphabets1(e, t) {
                        try {
                            if (window.event) {
                                var charCode = window.event.keyCode;
                            } else if (e) {
                                var charCode = e.which;
                            } else {
                                return true;
                            }
                            if ((charCode == 60 || charCode == 62)) return false;
                            else return true;
                        } catch (err) {
                            alert(err.Description);
                        }
                    }
					
					
					
					
					
					
					 function isCharacterPlusandNumericandSomeSpecialChar(field) {
                        var validCheck = "1234567890 -+";
                        var pvalue = field.value;
                        var plength = pvalue.length;
                        var count = 0;
                        for (i = 0; i < plength + 1; i++) {
                            var z = pvalue.substr(i, 1);
                            if (validCheck.indexOf(z) == -1) {
                                field.focus();
                                field.value = field.value.substring(0, field.value.length - 1);
                                return false;
                            }
                        }
                        return true;
                    }
					
					
					 function isNumber(evt) {
                        evt = (evt) ? evt : window.event;
                        var charCode = (evt.which) ? evt.which : evt.keyCode;
                        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                            return false;
                        }
                        return true;
                    }
					
					
					
					
					
					
					function isNumbers(evt) {
                        evt = (evt) ? evt : window.event;
                        var charCode = (evt.which) ? evt.which : evt.keyCode;
                        if (charCode == 8 || charCode == 9 || charCode == 32 || charCode == 33 || charCode == 34 || charCode == 35 || charCode == 36 || charCode == 45 || charCode == 46 || charCode == 32 || charCode == 37 || charCode == 39 || charCode == 43 || charCode == 45 || charCode == 46 || charCode == 48 || charCode == 49 || charCode == 50 || charCode == 51 || charCode == 52 || charCode == 53 || charCode == 54 || charCode == 55 || charCode == 56 || charCode == 57 || charCode == 58 || charCode == 59) {
                            return true;
                        } else {
                            return false;
                        }
                    }
					 
					
					
					 (function (w, d, s, l, i) {
                         w[l] = w[l] || [];
                         w[l].push({
                             'gtm.start': new Date().getTime(),
                             event: 'gtm.js'
                         });
                         var f = d.getElementsByTagName(s)[0],
                             j = d.createElement(s),
                             dl = l != 'dataLayer' ? '&l=' + l : '';
                         j.async = true;
                         j.src = 'https://www.googletagmanager.com/gtm.js?id=' + i + dl;
                         f.parentNode.insertBefore(j, f);
                     })(window, document, 'script', 'dataLayer', 'GTM-NFLVMQ');
					
					
					
					
					
					
					
					
					
					