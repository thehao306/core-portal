var _tableVanBan;

$(document).ready(function () {
    InitTableVanBan();
});

function InitTableVanBan() {
    console.log($("#ImportFile").val());
    if (_tableVanBan != null) {
        _tableVanBan.destroy();
    }
    _tableVanBan = $("#DSVanBan").DataTable({
        "dom": "rt",
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "paging": false,
        "lengthChange": false,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": ($("#ImportFile").val() == '' ? '/Contents/imports/VanBan/export_van_ban_empty.json' : $("#ImportFile").val()),
            "dataSrc": "VanBans",
        },
        "columnDefs": [
            //{ "className": 'text-nowrap', "targets": [2, 3, -1] },
            { "width": '1%', "targets": [0, 1, 2, 3] },
            { "className": 'text-nowrap', "targets": [2, 3] }
        ],
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "VBID",
                "orderable": false,
                "className": "text-center",
                "defaultContent": "1"
            },
            {
                "data": "SoKyHieu",
                "orderable": false,
                "className": "text-center",
                "defaultContent": ""
            },
            {
                "data": "NgayPhatHanh",
                "orderable": false,
                "className": "text-center",
                "defaultContent": "",
                "render": function (data, type, row, meta) { return (data != null ? moment(row.NgayPhatHanh).format("DD/MM/YYYY") : ""); }
            },
            {
                "data": "TieuDe",
                "orderable": false,
                "defaultContent": ""
            },
        ]
    });
}

function ImportData() {
    //$("#ImportFile").val('export_van_ban_20230220082436.json'); // TEST
    console.log('ImportData: ' + $("#ImportFile").val());
    $.ajax({
        method: "POST",
        url: "/BackEnd/ImportVanBan/SaveFileData",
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