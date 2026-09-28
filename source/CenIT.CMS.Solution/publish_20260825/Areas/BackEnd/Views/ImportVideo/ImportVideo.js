var _tableVideo;

$(document).ready(function () {
    InitTableVideo();
});

function InitTableVideo() {
    console.log('InitTableVideo: ' + $("#ImportFile").val());
    if (_tableVideo != null) {
        _tableVideo.destroy();
    }
    _tableVideo = $("#DSVideo").DataTable({
        "dom": "rt",
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "paging": false,
        "lengthChange": false,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": ($("#ImportFile").val() == '' ? '/Contents/imports/Video/export_video_empty.json' : $("#ImportFile").val()),
            "dataSrc": "Videos",
        },
        "columnDefs": [
            //{ "className": 'text-nowrap', "targets": [2, 3, -1] },
            { "width": '1%', "targets": [0, -1] },
        ],
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "TitleVideo",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "FileName",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "DateUpdated",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) { return (data != null ? moment(data).format("DD/MM/YYYY") : ""); }
            },
        ]
    });
}

function ImportData() {
    console.log('ImportData: ' + $("#ImportFile").val());
    $.ajax({
        method: "POST",
        url: "/BackEnd/ImportVideo/SaveFileData",
        data: {
            importFile: $("#ImportFile").val()
        },
        dataType: "JSON",
        success: function (response) {
            if (response.status) {
                eval(response.message);
            }
            else {
                eval(response.message);
            }
        }
    });

}