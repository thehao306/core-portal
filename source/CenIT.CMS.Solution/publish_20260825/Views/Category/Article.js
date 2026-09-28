var _ArticleActionURLs = {
    Article_GetData: "/Category/ArticleGetByCatID"
};
var _tableArticle;

$(document).ready(function () {
    InitTableArticle();
});

function InitTableArticle() {
    _tableArticle = $("#DSArticle").DataTable({
        "dom": 'tpr',
        "responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": _ArticleActionURLs.Article_GetData,
            "data": {
                CatID: function () { return $("#CatID").val(); }
            },
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "CatNewsHtmlText",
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