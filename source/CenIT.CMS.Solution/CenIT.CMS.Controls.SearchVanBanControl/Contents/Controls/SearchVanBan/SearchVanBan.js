var culture = window.App.culture || 'vi-vn';

function getParameterByName(a, e) {
    void 0 === e && (e = window.location.href);
    var n = RegExp("[?&]" + (a = a.replace(/[\[\]]/g, "\\$&")) + "(=([^&#]*)|&|#|$)").exec(e);
    return n ? (n[2] ? decodeURIComponent(n[2].replace(/\+/g, " ")) : "") : null;
}
function btnClearClick() {
    $("#SearchData_SearchVanBan #SearchContent #TuKhoa").val(""),
        $("#SearchData_SearchVanBan #SearchContent #Nam").val(""),
        $("#SearchData_SearchVanBan #SearchContent #Nam").trigger("change"),
        $("#SearchData_SearchVanBan #SearchContent #LoaiVanBanID").val(""),
        $("#SearchData_SearchVanBan #SearchContent #LoaiVanBanID").trigger("change"),
        $("#SearchData_SearchVanBan #SearchContent #NoiBanHanhID").val(""),
        $("#SearchData_SearchVanBan #SearchContent #NoiBanHanhID").trigger("change"),
        $("#SearchData_SearchVanBan #SearchContent #LinhVucID").val(""),
        $("#SearchData_SearchVanBan #SearchContent #LinhVucID").trigger("change"),
        $("#SearchData_SearchVanBan #SearchContent #ChuyenMucID").val(""),
        $("#SearchData_SearchVanBan #SearchContent #ChuyenMucID").trigger("change");
}
function btnSearchClick() {
    console.log("ABC",culture);
    var a = window.location.origin + `/${culture}/van-ban/timkiem?id=0&`,
        e = $("#SearchData_SearchVanBan #SearchContent #TuKhoa").val(),
        n = $("#SearchData_SearchVanBan #SearchContent #Nam").val(),
        r = $("#SearchData_SearchVanBan #SearchContent #LoaiVanBanID").val(),
        t = $("#SearchData_SearchVanBan #SearchContent #NoiBanHanhID").val(),
        c = $("#SearchData_SearchVanBan #SearchContent #LinhVucID").val(),
        m = $("#SearchData_SearchVanBan #SearchContent #ChuyenMucID").val();
    (a += "tl=" + r + "&bh=" + t + "&n=" + n + "&lv=" + c + "&cm=" + (m || "") + "&q=" + e), (window.location.href = a);
}
$(document).ready(function () {
    getParameterByName("id");
    var a = getParameterByName("tl");
    $("#SearchData_SearchVanBan #SearchContent #LoaiVanBanID").val(a).trigger("change.select2");
    var e = getParameterByName("bh");
    $("#SearchData_SearchVanBan #SearchContent #NoiBanHanhID").val(e).trigger("change.select2");
    var n = getParameterByName("n");
    $("#SearchData_SearchVanBan #SearchContent #Nam").val(n).trigger("change.select2");
    var r = getParameterByName("lv");
    $("#SearchData_SearchVanBan #SearchContent #LinhVucID").val(r).trigger("change.select2");
    var m = getParameterByName("cm");
    if (m) {
        $("#SearchData_SearchVanBan #SearchContent #ChuyenMucID").val(m).trigger("change.select2");
    }
    var t = getParameterByName("q");
    $("#SearchData_SearchVanBan #SearchContent #TuKhoa").val(t);
});
