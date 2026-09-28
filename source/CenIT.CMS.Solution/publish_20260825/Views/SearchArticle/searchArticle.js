$(document).ready(function () {
    var question = $('#q').val();
    // _hightlight tiêu đề
    _hightlight(question.toLowerCase(), 'tieu_de_tin_bai');
    // _hightlight trích dẫn
    _hightlight(question.toLowerCase(), 'trich_dan_tin_bai');
})

function _hightlight(keyToLowerCase, idContent) {
    var elements = $('[id=' + idContent + ']');

    for (var i = 0; i < elements.length; i++) {
        var noiDung = elements[i].innerHTML;
        // chuyển thành cùng kiểu chữ thường với key
        var noiDungToLowerCase = noiDung.toLowerCase();

        // tìm vị trí tuKhoa trong noiDung
        var start = noiDungToLowerCase.indexOf(keyToLowerCase);
        var end = start + keyToLowerCase.length;

        // nếu vị trí bắt đầu > 0 thì tiếp tục, nếu nó < 0 thì thôi
        if (start >= 0) {
            // lấy từ khóa ban đầu trong chuỗi để tránh làm đổi định dạng nội dung trước đó
            var keyInContent = noiDung.substring(start, end);
            // gắn background yellow cho nó
            elements[i].innerHTML = noiDung.replace(keyInContent, '<span class="keyword">' + keyInContent + '</span>');
        }
    }
}