function loadTinTaiChinh(pageIndex) {
    $.ajax({
        url: '/TinTaiChinh/LoadTinTaiChinh',
        type: 'GET',
        data: {
            pageIndex: pageIndex
        },
        success: function (html) {
            $('#tin-tai-chinh-container').html(html);
        },
        error: function (err) {
            console.log(err);
        }
    });
}