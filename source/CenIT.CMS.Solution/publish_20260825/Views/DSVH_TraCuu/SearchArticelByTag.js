var _tableArticleByTag;
$(document).ready(function () {
    search();
});
function search() {
    if (_tableArticleByTag != null) {
        _tableArticleByTag.destroy();
    }
    _tableArticleByTag = $("#DSArticle").DataTable({
        "dom": 'tpr',
        "responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/SearchArticle/GetSearchArticleByTag",
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "id": 0,
                "tg": function () { return $("#tg").val(); },
                "q": '',
                "m": ''
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "TagNewsHtmlText",
                "class": "p-1",
                "defaultContent": "",
                "orderable": true
            }
        ],
        drawCallback: function () {
            var page_min = 1;
            var $api = this.api();
            var pages = $api.page.info().pages;
            var rows = $api.data().length;

            if (rows <= page_min) {
                // Not enough rows for really any features, hide filter/pagination/length
                $("#DSArticle").next('.dataTables_info').css('display', 'none')
                $("#DSArticle").next('.dataTables_paginate').css('display', 'none');

                $("#DSArticle").prev('.dataTables_filter').css('display', 'none')
                $("#DSArticle").prev('.dataTables_length').css('display', 'none')
            } else if (pages === 1) {
                // With this current length setting, not more than 1 page, hide pagination
                $("#DSArticle").next('.dataTables_info').css('display', 'none')
                $("#DSArticle").next('.dataTables_paginate').css('display', 'none');
            } else {
                // SHow everything
                $("#DSArticle").next('.dataTables_info').css('display', 'block')
                $("#DSArticle").next('.dataTables_paginate').css('display', 'block');
            }
        }
    });
}