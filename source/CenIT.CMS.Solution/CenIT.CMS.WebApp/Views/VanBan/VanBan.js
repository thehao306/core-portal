var culture = window.App.culture || 'vi-vn';

var _VanBanActionURLs = {
    VanBan_GetData: `/${culture}/VanBan/Get`
};
var _tableVanBan;


$(document).ready(function () {
    search();
});

function search() {
    if (_tableVanBan != null) {
        _tableVanBan.destroy();
    }
    _tableVanBan = $("#DSVanBan").DataTable({
        "responsive": true,
        //"sDom": 'tp',
        "columnDefs": [
            { "className": 'text-nowrap', "targets": [0] },
            { "width": "1%", "targets": [-1, 1, 3] },
            { "width": "60%", "targets": 4 },
        ],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "searching": false,
        "info": false,
        "pageLength": 20,
        "ajax": {
            "url": _VanBanActionURLs.VanBan_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "LoaiVanBanID": function () { return $("#SearchData_Hidden #LoaiVanBanID").val(); },
                "ChuyenMucID": function () { return $("#SearchData_Hidden #ChuyenMucID").val(); },
                "Nam": function () { return $("#SearchData_Hidden #Nam").val(); },
                "LinhVucID": function () { return $("#SearchData_Hidden #LinhVucID").val(); },
                "NoiBanHanhID": function () { return $("#SearchData_Hidden #NoiBanHanhID").val(); },
                "TuKhoa": function () { return $("#SearchData_Hidden #TuKhoa").val(); },
            }
        },
        "columns": [
            {
                "data": "",
                "orderable": false,
                "className": "td-toggle-details pos-rel",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return '';
                }
            },
            {
                "data": "",
                "className": "text-center",
                "defaultContent": "1",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            {
                "data": "SoKyHieu",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '';
                    if (type === "display") {
                        if (data != null) {
                            html += '<span class="text-nowrap">';
                            html += '<a style="color:black" href="/' + culture + '/VanBan/Detail/' + row.VBID + '">' + data + '</a>';
                            html += '</span>';
                        }
                    }
                    return html;
                }
            },
            {
                "data": "NgayPhatHanh",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = "";
                    if (type === "display") {
                        if (data != null) {
                            html += "<div>";
                            html += '<a style="color:black" href="/' + culture + '/VanBan/Detail/' + row.VBID + '">' + (data != null ? moment(data).format("DD/MM/YYYY") : "") + "</>";
                            html += "</div>";
                        }
                    }
                    return html;
                }
            },
            {
                "data": "TieuDe",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = "";
                    if (type === "display") {
                        if (data != null) {
                            html += "<div>";
                            html += '<a style="color:black" href="/' + culture + '/VanBan/Detail/' + row.VBID + '">' + data + "</a>";
                            html += "</div>";
                        }
                    }
                    return html;
                }
            },
            {
                "data": "ListFileUploads",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = "";
                    if (type === "display") {
                        if (data.length > 0) {
                            for (var i = 0; i <= data.length - 1; i++) {
                                html += "<div style='text-align: center'>";
                                html += "<a href='/VanBan/Download/" + data[i].FileID + "'  data-original-title='" + data[i].Ten + "' data-rel='tooltip' data-toggle='tooltip' title=''><i class='fa fa-download'></i><span></span></a>";
                                html += "</div>";
                            }
                        }
                    }
                    return html;
                }
            }
        ]
    });
}

function LoadDetail(VBID) {
    $.ajax({
        url: "/VanBan/Detail",
        type: "POST",
        data: {
            id: VBID
        },
        dataType: "JSON",
        success: function (data) {
        },
        error: function (jqXHR, textStatus, errorThrown) {
            if (jqXHR.status == 401) {
                location.reload();
            }
        }
    });
}

function VanBan_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableVanBan.ajax.reload(null, false);
                response.status = undefined;
                var urlAction = $("#ModalContent #modal_" + formId + " form").attr("action");
                $("#ModalContent #modal_" + formId + " #modal-content").load(urlAction, function (data, textStatus, xhr) {
                    _initElement();
                });
            }
        } else {
            $("#ModalContent #modal_" + formId).modal("hide");
            $("#ModalContent #modal_" + formId).on("hidden.bs.modal",
                function () {
                    if (response.status != undefined) {
                        eval(response.message);
                        _tableVanBan.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

