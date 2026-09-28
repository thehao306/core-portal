//var month = new Date().getMonth();
//var year = new Date().getFullYear();
var selectedDate = null;
var soLuongDaDangKy = null;
var soLuongChoPhep = null;
var calendar = null;

jQuery(function ($) {
    if (!window.Intl) {
        return;
    }

    //hide/show relevant alert messages according to device
    if ("ontouchstart" in window) {
        $("#alert-1").removeClass("d-none");
        $("#alert-2").addClass("d-none");
    }

    // initialize the external events
    calendar = new FullCalendar.Draggable(document.getElementById("external-events"),
        {
            itemSelector: ".fc-event",
            longPressDelay: 50,
            eventData: function (eventEl) {
                return {
                    title: eventEl.innerText,
                    classNames: eventEl.getAttribute("data-class").split(" ")
                };
            }
        });

    // change styling options and icons
    FullCalendar.BootstrapTheme.prototype.classes = {
        root: "fc-theme-bootstrap",
        table: "table-bordered table-bordered brc-default-l2 text-secondary-d1 h-95",
        tableCellShaded: "bgc-secondary-l3",
        buttonGroup: "btn-group",
        button: "btn btn-white btn-h-lighter-blue btn-a-blue",
        buttonActive: "active",
        popover: "card card-primary",
        popoverHeader: "card-header",
        popoverContent: "card-body",
    };
    FullCalendar.BootstrapTheme.prototype.baseIconClass = "fa";
    FullCalendar.BootstrapTheme.prototype.iconClasses = {
        close: "fa-times",
        prev: "fa-chevron-left",
        next: "fa-chevron-right",
        prevYear: "fa-angle-double-left",
        nextYear: "fa-angle-double-right"
    };
    FullCalendar.BootstrapTheme.prototype.iconOverrideOption = "FontAwesome";
    FullCalendar.BootstrapTheme.prototype.iconOverrideCustomButtonOption = "FontAwesome";
    FullCalendar.BootstrapTheme.prototype.iconOverridePrefix = "fa-";

    //for some random events to be added
    var date = new Date();
    var m = date.getMonth();
    var y = date.getFullYear();

    var day1 = Math.random() * 20 + 2;
    var day2 = Math.random() * 25 + 1;
    // initialize the calendar
     calendar = new FullCalendar.Calendar(document.getElementById("calendar"),
        {
            themeSystem: "bootstrap",
            locale: 'vi',
            headerToolbar: {
                start: "prev,next today",
                center: "title",
                end: "dayGridMonth,listWeek"
            },
            buttonText: {
                today: 'Hôm nay',
                month: 'Tháng',
                week: 'Tuần',
                day: 'Ngày',
                list: 'Danh sách'
            },
            editable: false,
            eventStartEditable: false,
            eventDurationEditable: false,
            selectable: true,
            selectLongPressDelay: 200,

            select: function (date) {
                //selectedDate = date.start.toISOString();
                //loadCaptcha();
                //loadThongTin(selectedDate);
                //$("#modalNguoiTruc").modal("show");
            },


            editable: true,
            droppable: true,

            drop: function (info) {
                // is the "remove after drop" checkbox checked?
                if (document.getElementById("drop-remove").checked) {
                    info.draggedEl.parentNode.removeChild(info.draggedEl);
                }
            },
            droppable: true,

            datesSet: function (info) {     
                currentMonth = info.view.currentStart.getMonth() + 1;
                currentYear = info.view.currentStart.getFullYear();
                console.log("Tháng hiện tại: " + currentMonth + ", Năm hiện tại: " + currentYear);

                // Gọi API để lấy sự kiện cho tháng hiện tại
                callAPI_LoadDS(currentMonth, currentYear);
            },
          
            eventContent: function (arg) {

                var tenTruong = arg.event.extendedProps.TenTruong || "";
                var trangThai = arg.event.extendedProps.TrangThai || "";

                var thoiGian = arg.event.extendedProps.ThoiGian || "";
                var isLock = arg.event.extendedProps.isLock || false;
                var reason = arg.event.extendedProps.reason || "";

                var badgeClass = trangThai === "Đã duyệt"
                    ? "badge-success"
                    : "badge-warning";

                return {
                    html: isLock ? `
                        <div class="fc-event-custom">
                            <div class="fc-event-school">
                                <i class="fas fa-bell mr-1"></i>${reason}
                            </div>
                            <div class="fc-event-status">
                                <span class="badge badge-danger">
                                    ${trangThai}
                                </span>
                            </div>
                        </div>
                    `
                    : `
                        <div class="fc-event-custom">
                            <div class="fc-event-school">
                                <i class="fas fa-school mr-1"></i>${tenTruong}
                            </div>
                            <div class="fc-event-school">
                                <i class="far fa-clock mr-1"></i>${thoiGian}
                            </div>
                            <div class="fc-event-status">
                                <span class="badge ${badgeClass}">
                                    ${trangThai}
                                </span>
                            </div>
                        </div>
                    `
                };
            },

            eventClick: function (info) {

                var id = info.event.extendedProps.id;
                var isLock = info.event.extendedProps.isLock || false;

                if (!isLock) {

                    $("#detailDangKyThamQuanModal .modal-body")
                        .load("/DangKyThamQuan/Detail/" + id, function () {
                            $("#detailDangKyThamQuanModal").modal("show");
                        });
                }
            }
        });

    // Load events from API

    calendar.render();

});


// Hàm chuyển đổi từ Unix timestamp sang Date
function convertToFullCalendarEvent(res) {
    if (res && res.dataNgayKhoa) {
        dsNgayKhoa = res.dataNgayKhoa.map(item => ({
            ...item,
            DateNumber: parseInt(item.Date.match(/\d+/)[0], 10)
        }))
    }

    var dsNgayLock = [] 
    if (res && res.dataNgayKhoa) {
        dsNgayLock = res.dataNgayKhoa.map(item => {
            const timestamp = parseInt(item.Date.match(/\d+/)[0], 10);

            var statusText = "Đã khóa";
            var className = "bg-lock-custom";

            return {
                title: statusText,
                start: new Date(timestamp),
                allDay: true,
                className: className,
                extendedProps: {
                    id: item.DangKyThamQuan_ID,
                    TenTruong: "Đã khóa",
                    TrangThai: statusText,
                    isLock: true,
                    reason: item.Reason,
                }
            };

        })
    }

    var dsDangKy = res.data.map(item => {

        const timestamp = parseInt(item.NgayDangKy.match(/\d+/)[0], 10);

        var statusText = "";
        var className = "";

        switch (item.DaDuyet) {
            case true:
                statusText = "Đã duyệt";
                className = "bg-duyet-custom";
                break;
            case false:
                statusText = "Chờ duyệt";
                className = "bg-duyet-custom";
                break;         
        }

        //return {
        //    //  title: item.TenTruong + " - " + statusText,
        //    title: `<a id="detailDangKyThamQuanModal" {8}="" data-modal="" data-modal-id="detailDangKyThamQuanModal" data-rel="tooltip" title="" href="/DangKyThamQuan/Detail/${item.DangKyThamQuan_ID}" data-original-title="Xem chi tiết nội dung đăng ký tham quan">${item.TenTruong}</a>`,
        //    start: new Date(timestamp),
        //    allDay: true,
        //    className: className
        //};
        return {
            title: item.TenTruong + " - " + statusText,
            start: new Date(timestamp),
            allDay: true,
            className: className,
            extendedProps: {
                id: item.DangKyThamQuan_ID,
                TenTruong: item.TenTruong,
                TrangThai: statusText,
                ThoiGian: item.ThoiGian,
                isLock: false,
            }
        };

    });

    return [...dsNgayLock, ...dsDangKy]
}



function loadEventsIntoSelect(events, selectedUserId = null) {
    var select = $('select.calendar_custom');
    select.empty(); // Xóa các option cũ nếu cần

    events.forEach(event => {
        var isSelected = selectedUserId && event.UserId == selectedUserId ? 'selected' : '';
        select.append('<option value="' + event.UserId + '" ' + isSelected + '>' + event.FullName + '</option>');
    });
}

$(document).on("submit", "#formNguoiTruc", function (ev) {

    ev.preventDefault();

    var form = this;
    var soLuong = parseInt($(form).find("[name='SoLuong']").val()) || 0;

    var formData = new FormData(form);

    if (selectedDate) {
        formData.append("NgayDangKy", selectedDate);
    }
    if (soLuongDaDangKy > soLuongChoPhep) {
        eval(showNotify('Thất bại', 'fa fa-exclamation-circle', 'Không cho phép đăng ký khi đã vượt quá số lượng cho phép trong ngày', '', '', 'Error', 'bl'));
        return;
    }
    if (soLuongDaDangKy + soLuong > soLuongChoPhep) {
        eval(showNotify('Thất bại', 'fa fa-exclamation-circle', 'Không cho phép đăng ký khi đã vượt quá số lượng cho phép trong ngày', '', '', 'Error', 'bl'));
        return;

    }
    $.ajax({
        type: 'POST',
        url: '/DangKyThamQuan/Add',
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {

            // validate fail => partial html
            if (response && response.includes && response.includes("<form")) {
                loadCaptcha();
                loadThongTin(selectedDate);

                $("#modalNguoiTruc .modal-body").html(response);

                if (typeof _initInputFile_FileCongVan === "function") {
                    _initInputFile_FileCongVan();
                }

                return;
            }
            // save success
            if (response.status) {

                $("#modalNguoiTruc").modal("hide");
                eval(response.message);
                var ngay = $("#NgayDangKy").val();
                var parts = ngay.split("/");
                var selectedDate_reload = new Date(parts[2], parts[1] - 1, parts[0]);
                var month = selectedDate_reload.getMonth() + 1; // Lấy tháng của sự kiện (getMonth() trả về 0-11 nên cần +1)
                var year = selectedDate_reload.getFullYear();   // Lấy năm của sự kiện
                callAPI_LoadDS(month, year);
                form.reset();


            }
        }
    });
});
$("#modalNguoiTruc").on("hidden.bs.modal", function () {
    var form = this.querySelector("form");
    if (form) form.reset();
    $(".field-validation-error.text-danger").html('');
});

function loadCaptcha() {
    $.get('/DangKyThamQuan/RefreshCaptcha', function (data) {
        $('#renderCaptcha').html(data);
    });
}
function loadThongTin(selectedDate) {
    $.ajax({
        type: 'GET',
        url: '/DangKyThamQuan/GetSoLuongDaDangKy',
        data: {
            NgayDangKy: selectedDate
        },
        success: function (response) {
            if (response.status && response.data != null) {
                soLuongChoPhep = response.data.SoLuongChoPhepDangKy ?? 0;
                soLuongDaDangKy = response.data.SoLuongDaDangKy ?? 0;
                $("#infor").html(``);
                $("#infor").html(`Số lượng đã duyệt ${soLuongDaDangKy}/${soLuongChoPhep}`);

                // --- BỔ SUNG LOGIC XỬ LÝ ĐỊA ĐIỂM KHÓA ---
                var $selectDiaBan = $("#formNguoiTruc #smDiaBan");
                $selectDiaBan.find('option').prop('disabled', false);
                if (response.blockedIds && response.blockedIds.length > 0) {
                    $.each(response.blockedIds, function (index, val) {
                        $selectDiaBan.find('option[value="' + val + '"]').prop('disabled', true);
                    });
                }

                var currentValues = $selectDiaBan.val() || [];
                var validValues = currentValues.filter(function (val) {
                    return !$selectDiaBan.find('option[value="' + val + '"]').prop('disabled');
                });

                $selectDiaBan.val(validValues).trigger('change');
                $selectDiaBan.select2({
                    allowClear: false,
                    width: "element"
                });

                $("#modalNguoiTruc").modal("show");
            } else {
                var msg = response.message ? response.message : "Ngày đã chọn không được phép đăng ký";
                showNotify('Thất bại', 'fa fa-exclamation-circle', msg, '', '', 'Error', 'bl');
            }
        }
    });
}
$(document).on("submit", "#formChonNgay", function (e) {

    e.preventDefault();

    var ngay = $("#NgayDangKy").val();

    if (!ngay) {
        showNotify('Thất bại', 'fa fa-exclamation-circle', 'Vui lòng chọn ngày', '', '', 'Error', 'bl');
        return;
    }

    // convert sang ISO nếu backend đang dùng ISO
    var parts = ngay.split("/");
    selectedDate = new Date(parts[2], parts[1] - 1, parts[0]).toISOString();

    loadCaptcha();
    loadThongTin(selectedDate);

});


function callAPI_LoadDS(month, year) {

    $.ajax({
        type: 'POST',
        url: '/DangKyThamQuan/GetDSByMonthAndYear',

        data: {
            month: month,
            year: year
        },

        success: function (res) {

            if (!res || !res.data) return;

            const events = convertToFullCalendarEvent(res);

            console.log(events)

            calendar.removeAllEvents();
            calendar.addEventSource(events);
        }
    });
}
$('#NgayDangKy').on('changeDate', function (e) {

    var date = e.date;
    calendar.gotoDate(date);
    var month = date.getMonth() + 1;
    var year = date.getFullYear();
    console.log(month, year);
    callAPI_LoadDS(month, year);
});
