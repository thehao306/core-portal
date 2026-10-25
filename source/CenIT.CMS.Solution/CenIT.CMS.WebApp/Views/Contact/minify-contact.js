$(function () {
    initContactForm();
});
function initContactForm() {
    loadCaptcha();
    $("#sendmail").off("click").on("click", function () {
        $("#Contact").submit();
    });

    $("#Contact").ajaxForm({
        success: function (response) {

            if (response && response.status !== undefined) {
                eval(response.message);
                setTimeout(function () {
                    window.location.reload();
                }, 500);
                return;
            }

            $("#bodyForm").html(response);

            initContactForm();
        }
    });
}

// valid captcha
function validateCaptcha(callback) {
    $.ajax({
        url: '/Contact/CheckCaptcha',
        type: 'POST',
        data: {
            CaptchaInputText: $('#CaptchaInputText').val()
        },
        success: function (res) {
            if (res.isValid) {
                $('#errCaptcha').text('');
                callback(true);
            } else {
                $('#errCaptcha').text(res.message);
                refreshCaptcha();
                callback(false);
            }
        }
    });
}

function loadCaptcha() {
    $.get('/Contact/RefreshCaptcha', function (data) {
        $('#renderCaptcha').html(data);
    });
}

// valid form liên hệ
function validateForm() {
    $("#Contact #errTen").text('');
    $("#Contact #errEmail").text('');
    $("#Contact #errPhone").text('');
    //$("#Contact #errTitle").text('');
    $("#Contact #errContent").text('');

    var tbTen = $("#Contact #ten").val();
    var tbEmail = $("#Contact #email").val();
    var tbPhone = $("#Contact #phone").val();
    //var tbTitle = $("#Contact #title").val();
    var tbContent = $("#Contact #content").val();
    var formIsValid = true;

    if (tbTen == '') {
        formIsValid = false;
        $("#Contact #errTen").text('[Tên người gửi] bắt buộc nhập');
    }
    /*
    if (tbEmail == '') {
        formIsValid = false;
        $("#Contact #errEmail").text('[Email] bắt buộc nhập');
    } else {
        if (!validateEmail(tbEmail)) {
            formIsValid = false;
            $("#Contact #errEmail").text('[Email] không đúng định dạng');
        }
    }
    */

    if (tbEmail != '' && !validateEmail(tbEmail)) {
        formIsValid = false;
        $("#Contact #errEmail").text('[Email] không đúng định dạng');
    }

    if (tbPhone == '') {
        formIsValid = false;
        $("#Contact #errPhone").text('[Số điện thoại] bắt buộc nhập');
    }

    //if (tbTitle == '') {
    //    formIsValid = false;
    //    $("#Contact #errTitle").text('[Tiêu đề] bắt buộc nhập');
    //}

    if (tbContent == '') {
        formIsValid = false;
        $("#Contact #errContent").text('[Nội dung] bắt buộc nhập');
    }
    return formIsValid;
}

// validate mail
function validateEmail(email) {
    var re = /\S+@\S+\.\S+/;
    return re.test(email);
}