# -*- coding: utf-8 -*-
import os

menu_css = """/* Chuẩn hóa độ rộng Sidebar (18.5rem = 296px), cố định chiều cao 100vh có thanh cuộn dọc mượt mà & chống rớt chữ tiếng Việt */
#sidebar.sidebar {
    --sidebar-width: 18.5rem !important;
}

#sidebar.sidebar:not(.collapsed),
#sidebar.sidebar:not(.collapsed) .sidebar-inner,
#sidebar.sidebar:not(.collapsed) .ace-scroll,
#sidebar.sidebar:not(.collapsed) .sidebar-section {
    width: 18.5rem !important;
    min-width: 18.5rem !important;
    max-width: 18.5rem !important;
    flex: 0 0 18.5rem !important;
}

@media (min-width: 1200px) {
    #sidebar.sidebar:not(.collapsed) .sidebar-inner {
        position: fixed !important;
        top: 0 !important;
        bottom: 0 !important;
        left: 0 !important;
        height: 100vh !important;
        max-height: 100vh !important;
        z-index: 1020 !important;
    }
}

#sidebar.sidebar .sidebar-inner {
    -ms-flex-direction: column;
    display: -ms-flexbox !important;
    display: flex !important;
    flex-direction: column !important;
    height: 100vh !important;
    max-height: 100vh !important;
    overflow-x: hidden !important;
    overflow-y: hidden !important;
    padding: inherit;
    visibility: visible;
    width: inherit;
}

/* Cho phép vùng menu cuộn dọc mượt mà bằng chuột (mouse wheel) khi mở nhiều menu con */
#sidebar.sidebar .ace-scroll,
#sidebar.sidebar .ace-scroll-mob {
    flex: 1 1 0% !important;
    min-height: 0 !important;
    height: auto !important;
    max-height: 100% !important;
    overflow-x: hidden !important;
    overflow-y: auto !important;
    overscroll-behavior: contain !important;
    -webkit-overflow-scrolling: touch !important;
    scrollbar-width: thin !important;
    scrollbar-color: rgba(255, 255, 255, 0.35) transparent !important;
}

#sidebar.sidebar .ace-scroll::-webkit-scrollbar {
    width: 6px !important;
}

#sidebar.sidebar .ace-scroll::-webkit-scrollbar-thumb {
    background-color: rgba(255, 255, 255, 0.32) !important;
    border-radius: 3px !important;
    border: none !important;
}

#sidebar.sidebar .ace-scroll::-webkit-scrollbar-track {
    background-color: transparent !important;
    border: none !important;
}

#sidebar.sidebar nav {
    padding-bottom: 3.5rem !important;
}

#sidebar.sidebar .nav-link {
    min-height: 2.45em !important;
    padding: 0.45rem 0.55rem 0.45rem 0.7rem !important;
    display: flex !important;
    align-items: center !important;
    flex-wrap: nowrap !important;
    white-space: nowrap !important;
    font-size: 0.92rem !important;
}

#sidebar.sidebar .submenu .nav-link {
    min-height: 2.2rem !important;
    padding: 0.35rem 0.5rem 0.35rem 1.05rem !important;
    font-size: 0.86rem !important;
}

#sidebar.sidebar .nav > .nav-item > .nav-link > .nav-icon {
    font-size: 1rem !important;
    margin-left: 0 !important;
    margin-right: 0.45rem !important;
    width: 1.25rem !important;
    flex: 0 0 1.25rem !important;
    text-align: center;
}

#sidebar.sidebar .submenu .nav-icon {
    font-size: 0.88rem !important;
    width: 1.1rem !important;
    margin-left: 0 !important;
    margin-right: 0.4rem !important;
    flex: 0 0 1.1rem !important;
    text-align: center;
}

/* Chống rớt dòng, rớt chữ tuyệt đối cho toàn bộ mục menu cha & con */
#sidebar.sidebar .nav-text,
#sidebar.sidebar .nav-text > span,
.sidebar .nav-text,
.sidebar .nav-text > span {
    flex: 1 1 auto !important;
    min-width: 0 !important;
    white-space: nowrap !important;
    word-break: normal !important;
    overflow-wrap: normal !important;
    overflow: hidden !important;
    text-overflow: ellipsis !important;
    display: block !important;
    line-height: 1.4 !important;
}

#sidebar.sidebar .nav-link > .caret {
    margin-left: auto !important;
    padding-left: 0.25rem !important;
    flex: 0 0 auto !important;
}

/* Triệt tiêu hoàn toàn dấu chấm tròn (bullet dot ::before) của Ace v4 khi hover/active trên submenu đã có icon */
#sidebar.sidebar .submenu .nav-text::before,
#sidebar.sidebar .submenu .nav-text::after,
#sidebar.sidebar .submenu .nav-item > .nav-link:hover > .nav-text::before,
#sidebar.sidebar .submenu .nav-item.active > .nav-link > .nav-text::before,
#sidebar.sidebar .submenu .nav-item.active:not(.open) > .nav-link > .nav-text::before,
.sidebar .submenu .nav-text::before,
.sidebar .submenu .nav-text::after,
.sidebar-dark .submenu .nav-text::before,
.sidebar-dark .submenu .nav-item > .nav-link:hover > .nav-text::before,
.sidebar-dark .submenu .nav-item.active:not(.open) > .nav-link > .nav-text::before,
.sidebar-color .submenu .nav-text::before,
.sidebar-color .submenu .nav-item > .nav-link:hover > .nav-text::before,
.sidebar-color .submenu .nav-item.active:not(.open) > .nav-link > .nav-text::before,
.sidebar-light .submenu .nav-text::before {
    display: none !important;
    content: none !important;
    width: 0 !important;
    height: 0 !important;
    opacity: 0 !important;
}

.mprofile {
    display: none !important;
}

@media screen and (max-width:992px) {
    .mprofile {
        display: block !important;
    }
}
"""

webapp = r"D:\MyProject\core_PortalWebsite\source\CenIT.CMS.Solution\CenIT.CMS.WebApp"

# 1. Write _MenuStyle.css
with open(os.path.join(webapp, r"Views\Shared\_MenuStyle.css"), "w", encoding="utf-8") as f:
    f.write(menu_css.replace("\n", "\r\n"))

# 2. Embed <style> directly in BackEnd/_Menu.cshtml and Shared/_Menu.cshtml so browser cache NEVER blocks it
for rel in [r"Views\Shared\BackEnd\_Menu.cshtml", r"Views\Shared\_Menu.cshtml"]:
    p = os.path.join(webapp, rel)
    with open(p, "r", encoding="utf-8") as f:
        txt = f.read()
    if '<style id="inline-sidebar-fix">' not in txt:
        inline_block = (
            '<link href="~/Views/Shared/_MenuStyle.css?v=20261026_v5" rel="stylesheet" />\r\n<style id="inline-sidebar-fix">\r\n'
            + menu_css.replace("\n", "\r\n")
            + "\r\n</style>"
        )
        txt = txt.replace(
            '<link href="~/Views/Shared/_MenuStyle.css?v=20261026_v4" rel="stylesheet" />',
            inline_block,
        )
        with open(p, "w", encoding="utf-8") as f:
            f.write(txt)
        print("Embedded inline-sidebar-fix in", rel)

# 3. Also remove word-break:break-all from ace.min.css and ace.css directly
for ace_rel in [
    r"Contents\Base\plugins\ace_v4\dist\css\ace.min.css",
    r"Contents\Base\plugins\ace_v4\dist\css\ace.css",
]:
    ap = os.path.join(webapp, ace_rel)
    if os.path.exists(ap):
        with open(ap, "r", encoding="utf-8") as f:
            ac = f.read()
        ac_new = ac.replace("word-break:break-all", "word-break:normal").replace(
            "word-break: break-all", "word-break: normal"
        )
        if ac_new != ac:
            with open(ap, "w", encoding="utf-8") as f:
                f.write(ac_new)
            print("Patched word-break in", ace_rel)
