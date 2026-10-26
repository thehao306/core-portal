# -*- coding: utf-8 -*-
import os
import sys

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

roots = [
    r"D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\CenIT.CMS.Module.BackEnd",
    r"D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\CenIT.CMS.WebApp",
]

for root in roots:
    # 1. DetailNews/_TinBai.cshtml
    p_tinbai = os.path.join(root, r"Areas\BackEnd\Views\DetailNews\_TinBai.cshtml")
    with open(p_tinbai, "r", encoding="utf-8") as f:
        txt = f.read()

    old_cat = """        <div class="form-group row">
            <div class="col-sm-2 col-form-label text-sm-right pr-0">
                <label class="mb-0">
                    @Html.TitleFor(model => model.CatID)
                </label>
            </div>
            <div class="col-sm-9">
                @Html.DropDownListFor(model => model.CatID, new SelectList(Model.ListChuyenMucs, "CatID", "CatView"), "", new { @class = "form-control chosen-select w-100", @onchange = "resetDuongDan()" })
                <div>
                    @Html.ValidationMessageFor(model => model.CatID, "", new { @class = "text-danger" })
                </div>
            </div>
        </div>"""

    new_cat = """        <div class="form-group row">
            <div class="col-sm-2 col-form-label text-sm-right pr-0">
                <label class="mb-0 font-weight-bold text-primary-d1">
                    Chuyên mục <span class="badge badge-info">Đa chuyên mục</span>
                </label>
            </div>
            <div class="col-sm-9">
                @Html.HiddenFor(model => model.CatID, new { id = "CatID" })
                @Html.HiddenFor(model => model.CatIDsCsv, new { id = "CatIDsCsv" })
                <select id="SelectedCatIds" name="SelectedCatIds" multiple="multiple" class="form-control select2-multi-cat w-100" data-placeholder="-- Chọn 1 hoặc nhiều chuyên mục xuất bản --" onchange="syncPrimaryCatAndUrl()">
                    @if (Model.ListChuyenMucs != null)
                    {
                        var selectedCats = Model.SelectedCatIds ?? new List<int>();
                        if (!selectedCats.Any() && Model.CatID > 0)
                        {
                            selectedCats.Add(Model.CatID);
                        }
                        foreach (var cat in Model.ListChuyenMucs)
                        {
                            bool isSelected = selectedCats.Contains(cat.CatID);
                            <option value="@cat.CatID" @(isSelected ? "selected=\\"selected\\"" : "")>@cat.CatView</option>
                        }
                    }
                </select>
                <small class="form-text text-muted">
                    <i class="fa fa-info-circle text-info mr-1"></i>Có thể chọn <b>nhiều chuyên mục</b> cho cùng 1 bài viết. Chuyên mục đầu tiên được chọn sẽ làm chuyên mục chính (URL chuẩn SEO).
                </small>
                <div>
                    @Html.ValidationMessageFor(model => model.CatID, "", new { @class = "text-danger" })
                </div>
            </div>
        </div>"""

    old_theloai = """        <div class="form-group row">
            <div class="col-sm-2 col-form-label text-sm-right pr-0">
                <label class="mb-0">
                    @Html.TitleFor(model => model.TheLoai_ID)
                </label>
            </div>
            <div class="col-sm-5">
                @Html.DropDownListFor(model => model.TheLoai_ID, new SelectList(Model.ListTheLoaiTinBais, "KyHieu", "TenTheLoai", "Tin TH"), new { @class = "form-control chosen-select" })
                <div>
                    @Html.ValidationMessageFor(model => model.TheLoai_ID, "", new { @class = "text-danger" })
                </div>
            </div>
        </div>"""

    new_theloai = """        <div class="form-group row">
            <div class="col-sm-2 col-form-label text-sm-right pr-0">
                <label class="mb-0 font-weight-bold text-primary-d1">
                    Thể loại <span class="badge badge-purple">Đa thể loại</span>
                </label>
            </div>
            <div class="col-sm-9">
                @Html.HiddenFor(model => model.TheLoai_ID, new { id = "TheLoai_ID" })
                @Html.HiddenFor(model => model.TheLoaiIDsCsv, new { id = "TheLoaiIDsCsv" })
                <select id="SelectedTheLoaiIds" name="SelectedTheLoaiIds" multiple="multiple" class="form-control select2-multi-theloai w-100" data-placeholder="-- Chọn 1 hoặc nhiều thể loại tin bài --" onchange="syncPrimaryTheLoai()">
                    @if (Model.ListTheLoaiTinBais != null)
                    {
                        var selectedTheLoais = Model.SelectedTheLoaiIds ?? new List<int>();
                        if (!selectedTheLoais.Any() && Model.TheLoai_ID > 0)
                        {
                            selectedTheLoais.Add(Model.TheLoai_ID);
                        }
                        foreach (var tl in Model.ListTheLoaiTinBais)
                        {
                            bool isSelected = selectedTheLoais.Contains(tl.ID);
                            <option value="@tl.ID" @(isSelected ? "selected=\\"selected\\"" : "")>@tl.TenTheLoai (@tl.KyHieu)</option>
                        }
                    }
                </select>
                <small class="form-text text-muted">
                    <i class="fa fa-tags text-purple mr-1"></i>Có thể gắn <b>nhiều thể loại</b> cho bài viết (VD: Tin tổng hợp + Ảnh thời sự + Infographic).
                </small>
                <div>
                    @Html.ValidationMessageFor(model => model.TheLoai_ID, "", new { @class = "text-danger" })
                </div>
            </div>
        </div>"""

    old_filegroup_end = """            @if (!string.IsNullOrEmpty(Model.FileAttach))
            {
                <div class="form-group row">
                    <div class="col-md-3"></div>
                    <div class="col-md-8" style="margin-top: 5px">
                        <a href="@Model.FileAttach" target="_blank">
                            <i class="fa fa-download" aria-hidden="true"></i>
                            &nbsp;<span role="button"><u>@System.IO.Path.GetFileName(Model.FileAttach)</u></span>
                        </a>
                    </div>
                </div>
            }
        </div>"""

    new_filegroup_end = (
        old_filegroup_end
        + """

        <!-- KHU VỰC CẤU HÌNH XUẤT BẢN ĐA CỔNG (MULTI-PORTAL PUBLISHING) -->
        <div class="form-group row mt-3">
            <div class="col-sm-2 col-form-label text-sm-right pr-0">
                <label class="mb-0 font-weight-bold text-info-d2">
                    <i class="fa fa-globe mr-1"></i>Xuất bản Đa Cổng
                </label>
            </div>
            <div class="col-sm-9">
                @Html.Action("Widget", "MultiPortalPublish", new { area = "", contentType = "News", contentId = Model.ID })
            </div>
        </div>"""
    )

    old_js_init = """        // Tắt disabled tab khi ID > 0
        UndisabledTab();"""

    new_js_init = """        // Khởi tạo Select2 cho Đa chuyên mục & Đa thể loại
        if ($.fn.select2) {
            $('#SelectedCatIds').select2({
                placeholder: '-- Chọn 1 hoặc nhiều chuyên mục xuất bản --',
                allowClear: true,
                width: '100%'
            });
            $('#SelectedTheLoaiIds').select2({
                placeholder: '-- Chọn 1 hoặc nhiều thể loại tin bài --',
                allowClear: true,
                width: '100%'
            });
        }
        syncPrimaryCatAndUrl();
        syncPrimaryTheLoai();
        // Tắt disabled tab khi ID > 0
        UndisabledTab();"""

    old_reset_fn = """    // ham reset duong dan
    function resetDuongDan() {"""

    new_reset_fn = """    function syncPrimaryCatAndUrl() {
        var vals = $('#SelectedCatIds').val() || [];
        var primaryCat = vals.length > 0 ? vals[0] : '';
        $('#thongtincoban #CatID').val(primaryCat);
        $('#thongtincoban #CatIDsCsv').val(vals.join(','));
        resetDuongDan();
    }

    function syncPrimaryTheLoai() {
        var vals = $('#SelectedTheLoaiIds').val() || [];
        var primaryTl = vals.length > 0 ? vals[0] : '0';
        $('#thongtincoban #TheLoai_ID').val(primaryTl);
        $('#thongtincoban #TheLoaiIDsCsv').val(vals.join(','));
    }

    // ham reset duong dan
    function resetDuongDan() {"""

    txt_norm = txt.replace("\r\n", "\n")
    if "SelectedCatIds" not in txt_norm:
        assert old_cat in txt_norm, "old_cat not found in " + p_tinbai
        assert old_theloai in txt_norm, "old_theloai not found in " + p_tinbai
        assert old_filegroup_end in txt_norm, "old_filegroup_end not found in " + p_tinbai
        txt_norm = (
            txt_norm.replace(old_cat, new_cat)
            .replace(old_theloai, new_theloai)
            .replace(old_filegroup_end, new_filegroup_end)
            .replace(old_js_init, new_js_init)
            .replace(old_reset_fn, new_reset_fn)
        )
        with open(p_tinbai, "w", encoding="utf-8") as f:
            f.write(txt_norm.replace("\n", "\r\n"))
        print("Updated", p_tinbai)

    # 2. ManagerNews/_ThongTinCoBan.cshtml
    p_ttcb = os.path.join(root, r"Areas\BackEnd\Views\ManagerNews\_ThongTinCoBan.cshtml")
    with open(p_ttcb, "r", encoding="utf-8") as f:
        ttcb = f.read().replace("\r\n", "\n")

    if "PortalNames" not in ttcb:
        old_cat_row = """        <div class="row">
            <div class="col-sm-4 col-lg-6 text-sm-right"><b>Chuyên mục:</b></div>
            <div class="col">@Model.CatName</div>
        </div>"""
        new_cat_row = """        <div class="row">
            <div class="col-sm-4 col-lg-6 text-sm-right"><b>Chuyên mục (Đa chuyên mục):</b></div>
            <div class="col">
                @if (!string.IsNullOrWhiteSpace(Model.CatName))
                {
                    foreach (var cName in Model.CatName.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        <span class="badge badge-info mr-1 mb-1 px-2 py-1"><i class="fa fa-folder-open mr-1"></i>@cName.Trim()</span>
                    }
                }
            </div>
        </div>"""

        old_tl_row = """        <div class="row">
            <div class="col-sm-4 col-lg-6 text-sm-right"><b>Thể loại:</b></div>
            <div class="col">
                @Model.TheLoai_Name
            </div>
        </div>"""
        new_tl_row = """        <div class="row">
            <div class="col-sm-4 col-lg-6 text-sm-right"><b>Thể loại (Đa thể loại):</b></div>
            <div class="col">
                @if (!string.IsNullOrWhiteSpace(Model.TheLoai_Name))
                {
                    foreach (var tlName in Model.TheLoai_Name.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        <span class="badge badge-secondary mr-1 mb-1 px-2 py-1"><i class="fa fa-tag mr-1"></i>@tlName.Trim()</span>
                    }
                }
            </div>
        </div>"""

        portal_block = """
<div class="row mt-2">
    <div class="col-lg-10 col-sm-12">
        <div class="row align-items-center">
            <div class="col-sm-4 col-lg-3 text-sm-right"><b>Portal xuất bản:</b></div>
            <div class="col">
                @if (!string.IsNullOrWhiteSpace(Model.PortalNames))
                {
                    foreach (var pName in Model.PortalNames.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        <span class="badge badge-success mr-1 mb-1 px-2 py-1"><i class="fa fa-globe mr-1"></i>@pName.Trim()</span>
                    }
                }
                else
                {
                    <span class="badge badge-primary px-2 py-1"><i class="fa fa-globe mr-1"></i>Portal mặc định (#0)</span>
                }
            </div>
        </div>
    </div>
</div>
<div class="mt-2">
    @Html.Action("Widget", "MultiPortalPublish", new { area = "", contentType = "News", contentId = Model.ID })
</div>
"""
        ttcb = ttcb.replace(old_cat_row, new_cat_row).replace(old_tl_row, new_tl_row) + portal_block
        with open(p_ttcb, "w", encoding="utf-8") as f:
            f.write(ttcb.replace("\n", "\r\n"))
        print("Updated", p_ttcb)

    # 3. ManagerNews/Index.cshtml
    p_idx = os.path.join(root, r"Areas\BackEnd\Views\ManagerNews\Index.cshtml")
    with open(p_idx, "r", encoding="utf-8") as f:
        idx_txt = f.read().replace("\r\n", "\n")
    if "Portal xuất bản" not in idx_txt:
        old_th = """                        <th>@AppProcessor.Messagor.GetMessage("Column_No")</th>
                        <th>@AppProcessor.Messagor.GetMessage("Title_ChuyenMuc")</th>
                        <th style="width:50%;">@AppProcessor.Messagor.GetMessage("Title_BaiViet_Tieude")</th>"""
        new_th = """                        <th>@AppProcessor.Messagor.GetMessage("Column_No")</th>
                        <th style="width:18%;">Chuyên mục & Thể loại</th>
                        <th style="width:36%;">@AppProcessor.Messagor.GetMessage("Title_BaiViet_Tieude")</th>
                        <th style="width:16%;">Portal xuất bản</th>"""
        assert old_th in idx_txt, "old_th not found in " + p_idx
        idx_txt = idx_txt.replace(old_th, new_th)
        with open(p_idx, "w", encoding="utf-8") as f:
            f.write(idx_txt.replace("\n", "\r\n"))
        print("Updated", p_idx)

    # 4. ManagerNews/ManagerNews.js
    p_js = os.path.join(root, r"Areas\BackEnd\Views\ManagerNews\ManagerNews.js")
    with open(p_js, "r", encoding="utf-8") as f:
        js_txt = f.read().replace("\r\n", "\n")
    if "PortalNames" not in js_txt:
        old_cols = """        "columnDefs": [
            { "visible": false, "targets": [1, 5, 6, 7] },
            { "width": '1%', "targets": [-1, 0, 3, 4, 5, 6, 7] },
            { "width": '60%', "targets": [2] },
        ],
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            {
                "data": "CatName",
                "defaultContent": ""
            },
            {
                "data": "Headline",
                "defaultContent": ""
            },"""
        new_cols = """        "columnDefs": [
            { "visible": false, "targets": [6, 7, 8] },
            { "width": '1%', "targets": [-1, 0, 4, 5, 6, 7, 8] },
            { "width": '18%', "targets": [1] },
            { "width": '36%', "targets": [2] },
            { "width": '16%', "targets": [3] },
        ],
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            {
                "data": "CatName",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var html = '';
                    if (row.CatName) {
                        var cats = row.CatName.split(',');
                        for (var i = 0; i < cats.length; i++) {
                            var c = $.trim(cats[i]);
                            if (c) html += '<span class="badge badge-info mr-1 mb-1"><i class="fa fa-folder-open mr-1"></i>' + c + '</span>';
                        }
                    }
                    if (row.TheLoai_Name) {
                        var tls = row.TheLoai_Name.split(',');
                        for (var j = 0; j < tls.length; j++) {
                            var t = $.trim(tls[j]);
                            if (t) html += '<span class="badge badge-secondary mr-1 mb-1"><i class="fa fa-tag mr-1"></i>' + t + '</span>';
                        }
                    }
                    return html || (data || '');
                }
            },
            {
                "data": "Headline",
                "defaultContent": ""
            },
            {
                "data": "PortalNames",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var pNames = (row && row.PortalNames) ? row.PortalNames : (data || '');
                    if (!pNames) {
                        return '<span class="badge badge-light-primary border-1 brc-primary-m2"><i class="fa fa-globe mr-1"></i>Portal #0</span>';
                    }
                    var arr = pNames.split(',');
                    var badges = '';
                    for (var k = 0; k < arr.length; k++) {
                        var p = $.trim(arr[k]);
                        if (p) {
                            badges += '<span class="badge badge-success mr-1 mb-1"><i class="fa fa-globe mr-1"></i>' + p + '</span>';
                        }
                    }
                    return badges;
                }
            },"""
        assert old_cols in js_txt, "old_cols not found in " + p_js
        js_txt = js_txt.replace(old_cols, new_cols)
        with open(p_js, "w", encoding="utf-8") as f:
            f.write(js_txt.replace("\n", "\r\n"))
        print("Updated", p_js)

print("ALL 4 FILES UPDATED IN BOTH MODULE.BACKEND AND WEBAPP!")
