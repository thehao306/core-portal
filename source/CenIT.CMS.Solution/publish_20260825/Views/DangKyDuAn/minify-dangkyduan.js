$(function () {
    initDangKyDuAnForm();
});

function initDangKyDuAnForm() {
    loadCaptcha();
    $("#sendmail").off("click").on("click", function () {
        $("#DangKyDuAn").submit();
    });
    $("#DangKyDuAn").ajaxForm({
        success: function (response) {
            if (response && response.status !== undefined) {
                if (response.status === true) {
                    // Thành công: hiện modal thông báo
                    $('#successModal').modal('show');
                } else {
                    // Lỗi: hiện toastr thông báo lỗi, reload captcha
                    eval(response.message);
                    loadCaptcha();
                }
                return;
            }
            // Validation lỗi: re-render form body
            $("#bodyForm").html(response);
            initDangKyDuAnForm();
        }
    });
}

// valid captcha
function validateCaptcha(callback) {
    $.ajax({
        url: '/DangKyDuAn/CheckCaptcha',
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
    $.get('/DangKyDuAn/RefreshCaptcha', function (data) {
        $('#renderCaptcha').html(data);
    });
}

// valid form đăng ký dự án
function validateForm() {
    $("#DangKyDuAn #errTenNguoiDangKy").text('');
    $("#DangKyDuAn #errEmail").text('');
    $("#DangKyDuAn #errSdtNguoiDangKy").text('');
    $("#DangKyDuAn #errTenDuAn").text('');
    $("#DangKyDuAn #errNoiDungDinhHuong").text('');

    var tbTen = $("#DangKyDuAn #TenNguoiDangKy").val();
    var tbEmail = $("#DangKyDuAn #Email").val();
    var tbPhone = $("#DangKyDuAn #SdtNguoiDangKy").val();
    var tbTenDuAn = $("#DangKyDuAn #TenDuAn").val();
    var tbNoiDungDinhHuong = $("#DangKyDuAn #NoiDungDinhHuong").val();

    var formIsValid = true;

    if (tbTen == '') {
        formIsValid = false;
        $("#DangKyDuAn #errTenNguoiDangKy").text('[Tên người đăng ký] bắt buộc nhập');
    }

    if (tbEmail == '') {
        formIsValid = false;
        $("#DangKyDuAn #errEmail").text('[Email] bắt buộc nhập');
    } else if (!validateEmail(tbEmail)) {
        formIsValid = false;
        $("#DangKyDuAn #errEmail").text('[Email] không đúng định dạng');
    }

    if (tbPhone == '') {
        formIsValid = false;
        $("#DangKyDuAn #errSdtNguoiDangKy").text('[Số điện thoại] bắt buộc nhập');
    }


    if (tbTenDuAn == '') {
        formIsValid = false;
        $("#DangKyDuAn #errTenDuAn").text('[Tên dự án] bắt buộc nhập');
    }

    if (tbNoiDungDinhHuong == '') {
        formIsValid = false;
        $("#DangKyDuAn #errNoiDungDinhHuong").text('[Nội dung định hướng] bắt buộc nhập');
    }

    return formIsValid;
}

// validate mail
function validateEmail(email) {
    var re = /\S+@\S+\.\S+/;
    return re.test(email);
}