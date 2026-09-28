// [FIX] Giu danh sach file dang chon de khoi phuc khi form bi render lai
// (vd: captcha sai). Dropzone bi huy cung #bodyForm nen phai luu o day.
var pendingAttachments = [];

$(document).ready(function () {
    initContactForm();
});

function initContactForm() {
    loadCaptcha();
    $("#sendmail").off("click").on("click", function () {
        $("#Contact").submit();
    });

    $("#Contact").ajaxForm({
        beforeSubmit: function () {
            // Chup lai danh sach file NGAY TRUOC khi gui,
            // vi sau do #bodyForm co the bi thay the.
            pendingAttachments = [];
            var dz = window.contactAttachmentDropzone;
            if (dz && dz.files) {
                dz.files.forEach(function (f) {
                    if (f instanceof File && !f.isRejected) {
                        pendingAttachments.push(f);
                    }
                });
            }
            return true;
        },
        success: function (response) {

            if (response && response.status !== undefined) {
                // Display toast notification
                eval(response.message);

                // Reset form and clear Pell editor on successful submission
                if (response.status === true) {
                    setTimeout(function () {
                        // Clear form inputs
                        $("#ten").val('');
                        $("#email").val('');
                        $("#phone").val('');
                        $("#title").val('');
                        $("#content").val('');

                        // Clear Pell editor content
                        var editorElem = document.getElementById('pell-editor');
                        if (editorElem && editorElem.querySelector('[contenteditable="true"]')) {
                            editorElem.querySelector('[contenteditable="true"]').innerHTML = '';
                        }

                        // [FIX] Xoa sach tep dinh kem sau khi gui thanh cong.
                        // removeAllFiles(true) huy ca file dang cho -> preview bien mat.
                        if (window.contactAttachmentDropzone) {
                            window.contactAttachmentDropzone.removeAllFiles(true);
                        }
                        // Xoa luon input file an (dropzone dong bo qua day khi submit)
                        var attachmentInput = document.getElementById('TepDinhKem');
                        if (attachmentInput) {
                            attachmentInput.value = '';
                            try { attachmentInput.files = new DataTransfer().files; } catch (e) { }
                        }
                        // Khong con file nao can giu lai cho lan submit sau
                        pendingAttachments = [];

                        // Reload captcha
                        loadCaptcha();
                    }, 1500);
                }
                return;
            }

            // [FIX] Form bi render lai do loi validate (vd: captcha sai).
            // Dropzone cu nam trong #bodyForm nen bi huy cung file da chon.
            // -> Lay danh sach file TRUOC khi thay HTML, roi khoi tao lai dropzone
            //    voi chinh nhung file do.
            var keepFiles = pendingAttachments.slice();

            $("#bodyForm").html(response);

            // Script inline trong _ContactBody DA TU CHAY khi .html() chen vao DOM
            // -> da co 1 dropzone moi (rong). Goi lai voi danh sach file de khoi phuc;
            // ham co guard destroy() nen khong bi "Dropzone already attached.".
            // Boc try/catch: neu vi ly do nao do van loi, KHONG duoc de vang ra ngoai
            // vi se lam dut success() -> ajaxComplete khong chay -> LOADING TREO.
            try {
                if (typeof window.initAttachmentDropzone === "function") {
                    window.contactAttachmentDropzone = window.initAttachmentDropzone(keepFiles);
                }
            } catch (e) {
                if (window.console) { console.error("Khoi tao lai dropzone that bai:", e); }
            }

            try {
                initContactForm();
            } catch (e) {
                if (window.console) { console.error("initContactForm that bai:", e); }
            }
        }
    });
}

// valid captcha
/*function validateCaptcha(callback) {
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
}*/

/*function loadCaptcha() {
    $.get('/Contact/RefreshCaptcha', function (data) {
        $('#renderCaptcha').html(data);
    });
}*/
