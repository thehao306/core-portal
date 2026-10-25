function _onRemoveEle(t) {
    $("[id='" + t + "']").remove();
    $(".tooltip").tooltip("hide");
}

function _onLoad(t) {
    var a = $(t).attr("data-src");
    if (void 0 === a || a.length <= 0) return;
    $(t).addClass("control-loading");
    $(t).load(a, function (a, e, o) {
        $(t).removeClass("control-loading");
    });
}

function _initSortable() {
    $("#PanelsInPage").sortable({
        tolerance: "pointer",
        revert: "invalid",
        handle: "> .card-header"
    }).disableSelection();

    $(".controls").sortable({
        tolerance: "pointer",
        items: ".control",
        placeholder: "item-placeholder",
        revert: "invalid",
        handle: "> .card > .card-header",
        connectWith: ".controls",
        remove: function (t, a) {
            var $targetControls = a.item.parent().is('.controls') ? a.item.parent() : a.placeholder.parent();
            if (!$targetControls || $targetControls.length <= 0 || $targetControls.is('#Controls')) {
                $targetControls = $(t.originalEvent ? t.originalEvent.target : t.target).closest('.controls');
            }
            var e = $targetControls.closest('.panel');
            if (e.length <= 0 && t.originalEvent) {
                e = $(t.originalEvent.target).closest('.panel');
            }

            if (e.length > 0 && $(t.target).closest('.panel').length > 0) { }
            else if (e.length > 0) {
                var o = a.item.clone();
                o.find(".card-toolbar").removeClass("hidden");
                var r = e.children(".card-body"),
                    n = e.attr("panel"),
                    l = _createUUID(),
                    d = o.find('[class*="ConfigControl"]'),
                    i = d.attr("href");
                i = _updateQueryStringParameter(i, "controlId", l);
                i = _updateQueryStringParameter(i, "panelId", n);
                d.attr("href", i);

                var c = o.find('[class*="EditControl"]'),
                    s = c.attr("href");
                s = _updateQueryStringParameter(s, "controlId", l);
                s = _updateQueryStringParameter(s, "panelId", n);
                s = _updateQueryStringParameter(s, "controlSize", 6);
                c.attr("href", s);

                o.attr("id", l);
                o.attr("panel", n);
                o.removeClass("col-md-12");
                o.removeClass("col-sm-12");
                o.addClass("col-sm-6");
                o.attr("width", 6);
                o.find(".card-body").removeClass("collapse");

                var f = o.find(".card-body").attr("data-src");
                f = _updateQueryStringParameter(f, "controlId", l);
                o.find(".card-body").attr("data-src", f);
                o.find('.card-toolbar > a[data-action="close"]').attr("onclick", "_onRemoveEle('{0}')".format(l));

                r.append(o);
                $(this).sortable("cancel");
                _onLoad(o.find(".card-body"));
            }
        },
        start: function (t, a) { },
        stop: function (t, a) {
            var e = a.item;
            if (e.closest('#Controls').length > 0) {
                return;
            }
            var newPanel = e.closest('.panel');
            var o = newPanel.attr('panel');
            if (o && o !== "undefined") {
                e.attr("panel", o);
                var r = e.find('[class*="ConfigControl"]'),
                    n = r.attr("href");
                if (n) {
                    n = _updateQueryStringParameter(n, "panelId", o);
                    r.attr("href", n);
                }
                var l = e.find('[class*="EditControl"]'),
                    d = l.attr("href");
                if (d) {
                    d = _updateQueryStringParameter(d, "panelId", o);
                    l.attr("href", d);
                }
            }
            try {
                $(".controls").sortable("refresh");
            } catch (err) { }
        }
    }).disableSelection();
}

$(function () {
    _initSortable();
});

$(document).ready(function () {
    $(".panel .control .card-body").each(function (t, a) {
        _onLoad(a);
    });
});