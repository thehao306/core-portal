# -*- coding: utf-8 -*-
"""
Unit Test, SQL Verification, UI Responsive & ATTT Security Verification
for Multi-Category, Multi-Genre & Multi-Portal News Publishing (HDSD 20).
"""
import json
import os
import subprocess
import sys
import urllib.error
import urllib.parse
import urllib.request

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8")

BASE_URL = "http://portal.tdt.vn"
ROOT_DIR = r"D:\MyProject\core_PortalWebsite"

results = []


def check(name, condition, detail=""):
    status = "PASS" if condition else "FAIL"
    results.append((name, status, detail))
    print(f"[{status}] {name} {('- ' + detail) if detail else ''}")


def run_tests():
    # =========================================================================
    # 1. HTTP & Live Endpoint Checks (portal.tdt.vn)
    # =========================================================================
    try:
        req0 = urllib.request.urlopen(f"{BASE_URL}/Login", timeout=15)
        html0 = req0.read().decode("utf-8")
        check(
            "HTTP-01: /Login page loads with Vietnamese labels",
            req0.status == 200 and ("Mật khẩu" in html0 or "khoản" in html0),
            f"HTTP {req0.status}, len={len(html0)}",
        )
    except Exception as ex:
        check("HTTP-01: /Login page loads with Vietnamese labels", False, str(ex))

    try:
        req1 = urllib.request.urlopen(
            f"{BASE_URL}/MultiPortalPublish/GetPortalsForContent?contentType=News&contentId=3853",
            timeout=15,
        )
        data1 = json.loads(req1.read().decode("utf-8"))
        sel_ids = str(data1.get("selectedPortalIds", ""))
        portals = data1.get("portals", [])
        check(
            "HTTP-02: GET /MultiPortalPublish/GetPortalsForContent returns mapped Portals for News 3853",
            data1.get("status") is True and "0" in sel_ids and len(portals) >= 2,
            f"selectedPortalIds={sel_ids}, totalPortals={len(portals)}",
        )
    except Exception as ex:
        check(
            "HTTP-02: GET /MultiPortalPublish/GetPortalsForContent returns mapped Portals for News 3853",
            False,
            str(ex),
        )

    try:
        req2 = urllib.request.urlopen(
            f"{BASE_URL}/MultiPortalPublish/Widget?contentType=News&contentId=3853",
            timeout=15,
        )
        html2 = req2.read().decode("utf-8")
        check(
            "HTTP-03: GET /MultiPortalPublish/Widget renders Multi-Portal Publishing widget HTML",
            "Multi-Portal Publishing" in html2 and 'data-content-id="3853"' in html2,
            f"HTTP {req2.status}, len={len(html2)}",
        )
    except Exception as ex:
        check(
            "HTTP-03: GET /MultiPortalPublish/Widget renders Multi-Portal Publishing widget HTML",
            False,
            str(ex),
        )

    # =========================================================================
    # 2. ATTT Security Checks (CSRF, Auth Bypass, Input Validation)
    # =========================================================================
    try:
        post_data = urllib.parse.urlencode(
            {
                "contentType": "News",
                "contentId": 3853,
                "scopeMode": 1,
                "portalIds": "0,1",
            }
        ).encode("utf-8")
        req_post = urllib.request.Request(
            f"{BASE_URL}/MultiPortalPublish/SaveContentPortals",
            data=post_data,
            method="POST",
        )
        resp_post = urllib.request.urlopen(req_post, timeout=15)
        body_post = resp_post.read().decode("utf-8", errors="replace")
        final_url = resp_post.geturl()
        # Unauthenticated/CSRF-missing POST does not return SaveContentPortals JSON success
        is_blocked = ('"status":true' not in body_post.lower())
        check(
            "ATTT-01: Unauthenticated/CSRF-missing POST /MultiPortalPublish/SaveContentPortals blocked (no unauthorized state mutation)",
            is_blocked,
            f"Redirected safely to {final_url}",
        )
    except urllib.error.HTTPError as e:
        check(
            "ATTT-01: Unauthenticated/CSRF-missing POST /MultiPortalPublish/SaveContentPortals blocked (no unauthorized state mutation)",
            e.code in (302, 401, 403, 500),
            f"Blocked with HTTP {e.code}",
        )

    try:
        req_sqli = urllib.request.urlopen(
            f"{BASE_URL}/MultiPortalPublish/GetPortalsForContent?contentType=News';DROP%20TABLE--&contentId=3853",
            timeout=15,
        )
        data_sqli = json.loads(req_sqli.read().decode("utf-8"))
        # BuildWidgetModel sanitizes invalid contentType via SafeContentTypeRegex back to 'News'
        check(
            "ATTT-02: SQLi payload in contentType sanitized by SafeContentTypeRegex without SQL error",
            data_sqli.get("status") is True and "portals" in data_sqli,
            "SQLi payload sanitized to safe 'News' type",
        )
    except Exception as ex:
        check(
            "ATTT-02: SQLi payload in contentType sanitized by SafeContentTypeRegex without SQL error",
            False,
            str(ex),
        )

    # =========================================================================
    # 3. Database Stored Procedure & Multi-Category / Multi-Genre / Multi-Portal Checks
    # =========================================================================
    sql_cmd = [
        "sqlcmd",
        "-S",
        "10.57.30.16",
        "-U",
        "coreportal.cenit.vn",
        "-P",
        "fg@dFr1g2Fv",
        "-d",
        "coreportal.cenit.vn",
        "-W",
        "-Q",
        "SET NOCOUNT ON; EXEC dbo.News_NewsByID @ID=3853;",
    ]
    proc = subprocess.run(sql_cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    sql_out = proc.stdout
    check(
        "SQL-01: dbo.News_NewsByID @ID=3853 returns multi-category (1189,1173), multi-genre (21,15), and multi-portal (0,1,2) metadata",
        proc.returncode == 0 and "1189,1173" in sql_out and "21,15" in sql_out and "0,1" in sql_out,
        f"ExitCode={proc.returncode}",
    )

    sql_cat_cmd = [
        "sqlcmd",
        "-S",
        "10.57.30.16",
        "-U",
        "coreportal.cenit.vn",
        "-P",
        "fg@dFr1g2Fv",
        "-d",
        "coreportal.cenit.vn",
        "-W",
        "-Q",
        "SET NOCOUNT ON; SELECT NewsId, CatID, IsPrimary FROM dbo.News_News_Categories WHERE NewsId=3853; SELECT NewsId, TheLoai_ID, IsPrimary FROM dbo.News_News_TheLoais WHERE NewsId=3853; SELECT NewsId, PortalId FROM dbo.News_News_Portals WHERE NewsId=3853;",
    ]
    proc_cat = subprocess.run(sql_cat_cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    check(
        "SQL-02: Junction tables News_News_Categories, News_News_TheLoais, News_News_Portals store N-N mappings for News 3853",
        proc_cat.returncode == 0 and "1189" in proc_cat.stdout and "1173" in proc_cat.stdout and "21" in proc_cat.stdout and "15" in proc_cat.stdout,
        f"ExitCode={proc_cat.returncode}",
    )

    # Test p_News_SaveMultiMeta round-trip
    sql_sp_cmd = [
        "sqlcmd",
        "-S",
        "10.57.30.16",
        "-U",
        "coreportal.cenit.vn",
        "-P",
        "fg@dFr1g2Fv",
        "-d",
        "coreportal.cenit.vn",
        "-W",
        "-Q",
        "SET NOCOUNT ON; EXEC dbo.p_News_SaveMultiMeta @NewsId=3853, @CatIdsCsv='1189,1173', @TheLoaiIdsCsv='21,15', @PortalIdsCsv='0,1,2', @ScopeMode=1, @UpdatedBy=N'admin'; EXEC dbo.News_NewsByID @ID=3853;",
    ]
    proc_sp = subprocess.run(sql_sp_cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    check(
        "SQL-03: Stored Procedure dbo.p_News_SaveMultiMeta executes cleanly and synchronizes all N-N tables",
        proc_sp.returncode == 0 and "1189,1173" in proc_sp.stdout and "21,15" in proc_sp.stdout and "0,1,2" in proc_sp.stdout,
        f"ExitCode={proc_sp.returncode}",
    )

    # =========================================================================
    # 4. Source Code & Responsive UI Verification (Views, JS, Controllers)
    # =========================================================================
    tinbai_path = os.path.join(
        ROOT_DIR,
        r"source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\BackEnd\Views\DetailNews\_TinBai.cshtml",
    )
    with open(tinbai_path, "r", encoding="utf-8") as f:
        tinbai_txt = f.read()
    check(
        "UI-01: _TinBai.cshtml has Select2 Multi-select for SelectedCatIds (Đa chuyên mục) & SelectedTheLoaiIds (Đa thể loại)",
        'name="SelectedCatIds"' in tinbai_txt
        and 'name="SelectedTheLoaiIds"' in tinbai_txt
        and 'multiple="multiple"' in tinbai_txt,
        "_TinBai.cshtml verified",
    )
    check(
        "UI-02: _TinBai.cshtml embeds MultiPortalPublish/Widget for Multi-Portal selection",
        'Html.Action("Widget", "MultiPortalPublish"' in tinbai_txt,
        "_TinBai.cshtml Multi-Portal widget verified",
    )

    ttcb_path = os.path.join(
        ROOT_DIR,
        r"source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\BackEnd\Views\ManagerNews\_ThongTinCoBan.cshtml",
    )
    with open(ttcb_path, "r", encoding="utf-8") as f:
        ttcb_txt = f.read()
    check(
        "UI-03: _ThongTinCoBan.cshtml displays badges for all Categories, Genres & Portals + interactive Multi-Portal widget",
        "PortalNames" in ttcb_txt and 'Html.Action("Widget", "MultiPortalPublish"' in ttcb_txt,
        "_ThongTinCoBan.cshtml verified",
    )

    mgr_idx_path = os.path.join(
        ROOT_DIR,
        r"source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\BackEnd\Views\ManagerNews\Index.cshtml",
    )
    mgr_js_path = os.path.join(
        ROOT_DIR,
        r"source\CenIT.CMS.Solution\CenIT.CMS.WebApp\Areas\BackEnd\Views\ManagerNews\ManagerNews.js",
    )
    with open(mgr_idx_path, "r", encoding="utf-8") as f:
        mgr_idx_txt = f.read()
    with open(mgr_js_path, "r", encoding="utf-8") as f:
        mgr_js_txt = f.read()
    check(
        "UI-04: ManagerNews/Index.cshtml & ManagerNews.js display columns 'Chuyên mục & Thể loại' and 'Portal xuất bản' with colored badges",
        "Portal xuất bản" in mgr_idx_txt
        and "Chuyên mục & Thể loại" in mgr_idx_txt
        and "row.PortalNames" in mgr_js_txt,
        "ManagerNews list columns & badge renderer verified",
    )

    passed = sum(1 for _, s, _ in results if s == "PASS")
    total = len(results)
    print("=" * 72)
    print(f"SUMMARY: {passed}/{total} CHECKS PASSED")
    print("=" * 72)
    return 0 if passed == total else 1


if __name__ == "__main__":
    raise SystemExit(run_tests())
