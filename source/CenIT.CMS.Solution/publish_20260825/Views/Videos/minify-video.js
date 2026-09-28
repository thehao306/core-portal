$(document).ready(function () {
    var e = $("#hidden_view_albumID #Video_ID").val();
    0 != e && showMessage(e)
});
function showMessage(e) {
    var t = $("#title_" + e).text(),
    //o = $("#thumbNail_" + e).text(),
    //l = $("#path_" + e).text(),
    f = $("#frame_" + e);
    //console.log(f[0].innerHTML);
    document.getElementsByClassName("title_video")[0].innerHTML = t,
    //document.getElementsByClassName("container_video")[0].innerHTML = '<video controls poster="' + o.trim() + '" style="width:100%;max-height:550px;min-height:300px" loop="loop"><source src="' + l.trim() + '" /></video>',
    document.getElementsByClassName("container_video")[0].innerHTML = f[0].innerHTML,
    window.scrollTo({
        top: 100,
        behavior: "smooth"
    });
    var a = $("#hidden_view_albumID #Album_ID").val();
    //console.log(a),
    $.ajax({
        type: "GET",
        dataType: "json",
        url: "/Videos/UpdateView?Album_ID=" + a + "&Video_ID=" + e,
        success: function (t, o, l) {
            //console.log(t);
            var a = document.getElementById(e).getElementsByClassName("countView")[0].textContent,
            i = parseInt(a);
            i++,
            document.getElementById(e).getElementsByClassName("countView")[0].innerHTML = i
        },
        error: function (e, t, o) {
            console.log("AJAX call failed."),
            console.log(t + ": " + o)
        }
    })
}
