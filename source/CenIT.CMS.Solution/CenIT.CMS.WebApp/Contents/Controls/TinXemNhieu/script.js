function loadTinXemNhieu(pageSize, pageIndex) {
    $.ajax({
        url: '/Controls/TinXemNhieuControl/LoadTinXemNhieu',
        type: 'GET',
        data: {
            pageSize: pageSize,
            pageIndex: pageIndex
        },
        success: function (html) {
            $('#tin-xem-nhieu-container').html(html);
        },
        error: function (err) {
            console.log(err);
        }
    });
}