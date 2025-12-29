//$(document).ready(function () {
//    $('#userName').attr('disabled', true);
//});




        //configuration
var width = 250;
var animationSpeed = 1000;
var pause = 3000;
var currentSlide = 1;

//cache DOM
var $slider = $('#slider');
var $slideContainer = $slider.find('.slides');
var $slides = $slideContainer.find('.slide');



$('#Img' + (currentSlide + 1)).addClass('highlight');

/* uncomment following lines for auto slideshow*/
//var interval;
//$(function(){

//    function startSlider(){
//      interval = setInterval(function() {
//           $slideContainer.animate({
//            'margin-left': '-='+width
//            },animationSpeed, function(){
//            currentSlide++;
//            $('#Img'+(currentSlide+1)).addClass('highlight');
//            if (currentSlide === $slides.length){
//                currentSlide = 1;
//                $slideContainer.css({"margin-left":"0"});
//                $('#Img'+(currentSlide+1)).addClass('highlight');
//            }

//        });
//        $('#Img'+(currentSlide+1)).removeClass('highlight');
//        $('#Img'+(currentSlide+1)).addClass('imagesize');
//        }, pause);

//    }

//    function stopSlider(){
//        clearInterval(interval);
//    }

// $slider.on('mouseenter', stopSlider).on('mouseleave', startSlider);


// $('#Img'+(currentSlide+1)).addClass('highlight');
//startSlider();
// });

function displayNext() {
    $slideContainer.css({ "margin-left": '-=' + width });
    currentSlide++;
    $('#Img' + (currentSlide)).removeClass('highlight');
    $('#Img' + (currentSlide + 1)).addClass('highlight');
    if (currentSlide === $slides.length) {
        currentSlide = 1;
        $slideContainer.css({ "margin-left": "0" });
        $('#Img' + (currentSlide + 1)).addClass('highlight');
    }
    removeIndicator();
    $("#middle-highlighted").addClass('active');
    /* $('#Img'+(currentSlide+1)).removeClass('highlight');
     $('#Img'+(currentSlide+1)).addClass('imagesize');*/



    /*$('#Img'+(currentSlide+1)).addClass('highlight');  */
}

function displayPrevious() {
    if (currentSlide === 1) {
        return;
        /*                currentSlide = $slides.length;
                        $slideContainer.css({"margin-left": '-=' + width});
        */            }

    $slideContainer.css({ "margin-left": '+=' + width });

    $('#Img' + (currentSlide)).addClass('highlight');
    $('#Img' + (currentSlide + 1)).removeClass('highlight');
    removeIndicator();
    $("#middle-highlighted").addClass('active');
    currentSlide--;


}

function highlightleft() {
    $('#Img' + (currentSlide + 1)).removeClass('highlight');
    $('#Img' + (currentSlide + 2)).removeClass('highlight');
    $('#Img' + (currentSlide)).addClass('highlight');
    removeIndicator();
    $("#left-highlighted").addClass('active');
}


function highlightmiddle() {
    $('#Img' + (currentSlide)).removeClass('highlight');
    $('#Img' + (currentSlide + 2)).removeClass('highlight');
    $('#Img' + (currentSlide + 1)).addClass('highlight');
    removeIndicator();
    $("#middle-highlighted").addClass('active');
}

function highlightright() {
    $('#Img' + (currentSlide)).removeClass('highlight');
    $('#Img' + (currentSlide + 1)).removeClass('highlight');
    $('#Img' + (currentSlide + 2)).addClass('highlight');
    removeIndicator();
    $("#right-highlighted").addClass('active');
}


function removeIndicator() {
    $("#left-highlighted").removeClass('active');
    $("#middle-highlighted").removeClass('active');
    $("#right-highlighted").removeClass('active');
}

//Defines what is happening when clicking on the previous button
$("#arrowleft").click(displayPrevious);

//Defines what is happening when clicking on the next button
$("#arrowright").click(displayNext);

$("#left-highlighted").click(highlightleft);
$("#middle-highlighted").click(highlightmiddle);
$("#right-highlighted").click(highlightright);


var textBoxID = 1;

function textBoxSwitch() {
    /*    var $active = $('div#slideshow IMG.active');
        var $next = $active.next();

        $next.addClass('active');

        $active.removeClass('active');*/


    var $active = $('#remarks input.active');

    if ($active.length == 0) {
        $active = $('#remarks input:last');
    }

    // use this to pull the images in the order they appear in the markup
    /*    var $next =  $active.next().length ? $active.next()
            : $('#slideshow IMG:first');
    */
    /*var $next = $active.next().length ? $active.next() : $('#remarks input:first');  */

    var $next = $active.next();

    if ($next.length) {
        $active.next();
        textBoxID++;
    }
    else {
        $next = $('#remarks input:first');
        $("#progress").css({ "width": "0px" });
        textBoxID = 1;
    }


    /*  $('#textBoxCounter').each(function() {
            $(this).before($('<span>').text(textBoxID+"/4"));
          });*/

    $('#textBoxCounter').text(textBoxID + "/4")


    // uncomment the 3 lines below to pull the images in random order

    // var $sibs  = $active.siblings();
    // var rndNum = Math.floor(Math.random() * $sibs.length );
    // var $next  = $( $sibs[ rndNum ] );


    $active.addClass('last-active');

    /*$('#textBoxCounter').css({"color:#e7ecf5"})*/
    $("#progress").css({ "width": "+=" + "170%", "height": "3px" });

    $next.css({ opacity: 0.0 })
        .addClass('active')
        .animate({ opacity: 1.0 }, 1000, function () {
            $active.removeClass('active last-active');
        });


}

var textShowInterval;
$(function () {

    function startTextBoxShow() {
        textShowInterval = setInterval("textBoxSwitch()", 2000);
        $("#progress").css({ "width": "25%", "height": "3px" });
    }

    function stopTextShow() {
        clearInterval(textShowInterval);
    }

    $('#remarks').on('mouseenter', stopTextShow).on('mouseleave', startTextBoxShow);

    startTextBoxShow();



});

