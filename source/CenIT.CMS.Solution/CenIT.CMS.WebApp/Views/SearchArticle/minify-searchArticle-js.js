//searchArticle.js
$(document).ready(function () { var i = $("#q").val(); _hightlight(i.toLowerCase(), "tieu_de_tin_bai"), _hightlight(i.toLowerCase(), "trich_dan_tin_bai") }); function _hightlight(i, t) { for (var e = $("[id=" + t + "]"), n = 0; n < e.length; n++) { var a = e[n].innerHTML, r = a.toLowerCase().indexOf(i), h = r + i.length; if (r >= 0) { var o = a.substring(r, h); e[n].innerHTML = a.replace(o, '<span class="keyword">' + o + "</span>") } } }
//datatableArticle.js
jQuery(function (a) { a("#datatableArticles").DataTable({}) });