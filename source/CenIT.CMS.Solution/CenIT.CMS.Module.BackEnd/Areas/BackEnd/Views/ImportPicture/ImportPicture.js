var _tablePicture;

$(document).ready(function () {
    InitTablePicture();
});

function InitTablePicture() {
    console.log('InitTablePicture: ' + $("#ImportFile").val());
    if (_tablePicture != null) {
        _tablePicture.destroy();
    }
    _tablePicture = $("#DSPicture").DataTable({
        "dom": "rt",
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "paging": false,
        "lengthChange": false,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": ($("#ImportFile").val() == '' ? '/Contents/imports/Picture/export_picture_empty.json' : $("#ImportFile").val()),
            "dataSrc": "Pictures",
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
                "data": "TitlePicture",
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
        url: "/BackEnd/ImportPicture/SaveFileData",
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