
var _tableTinBai;

$(document).ready(function () {
    InitTableTinBai();
});

function InitTableTinBai() {
    console.log('InitTableTinBai: ' + $("#ImportFile").val());
    if (_tableTinBai != null) {
        _tableTinBai.destroy();
    }
    _tableTinBai = $("#DSTinBai").DataTable({
        "dom": "rt",
        "responsive": false,
        "columnDefs": [
            { "width": '1%', "targets": [2] },
            { "className": 'text-nowrap', "targets": [2, 3] }
        ],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "paging": false,
        "lengthChange": false,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": ($("#ImportFile").val() == '' ? '/Contents/imports/TinBai/export_tin_bai_empty.json' : $("#ImportFile").val()),
            "dataSrc": "TinBais",
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "Headline",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "ModifyDate",
                "defaultContent": "",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) { return (data != null ? moment(data).format("DD/MM/YYYY") : ""); }
            },
            {
                "data": "ScheduleDate",
                "className": "text-center",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.ScheduleDate).format("DD/MM/YYYY HH:mm:ss");
                    } else {
                        return "";
                    }
                }
            },
        ]
    });
}

function ImportData() {
    //$("#ImportFile").val('export_tin_bai_20230113151516.json'); // TEST
    console.log('ImportData: ' + $("#ImportFile").val());
    $.ajax({
        method: "POST",
        url: "/BackEnd/ImportTinBai/SaveFileData",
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