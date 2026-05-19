// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//$('#header').load('/Shared/Header?currentURL=' + window.location.pathname, function () {
//    $.getScript("/js/bootsnav.js");
//});

const take = 10;

function onShowModal(element) {
    $(element).modal();
}

function onHideModal(element) {
    $(element).modal('hide');
}

function toastNoti(type, title, msg) {
    switch (type) {
        case "info":
            toastr.info(msg, title);
            break;
            
        case "success":
            toastr.success(msg, title);
            break;
            
        case "warning":
            toastr.warning(msg, title);
            break;
            
        case "error":
            toastr.error(msg, title);
            break;
    }
}

function getFirstDayOfWeek(d) {
    // 👇️ clone date object, so we don't mutate it
    const date = new Date(d);
    const day = date.getDay(); // 👉️ get day of week

    // 👇️ day of month - day of week (-6 if Sunday), otherwise +1
    const diff = date.getDate() - day + (day === 0 ? -6 : 1);

    return new Date(date.setDate(diff));
}



function formatDateTime(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    
    return `${day}/${month}/${year} ${hours}:${minutes}`;
}

var workingHours = [
    {
      "Day": "Monday",
      "StartTime": "07:00",
      "EndTime": "16:30",
      "Duration": 30, 
      "IsUsed": true, 
      "Order": 1 
    },
    {
      "Day": "Tuesday",
      "StartTime": "07:00",
      "EndTime": "16:30",
      "Duration": 30,
      "IsUsed": true,
      "Order": 2
    },
    {
      "Day": "Wednesday",
      "StartTime": "07:00",
      "EndTime": "16:30",
      "Duration": 30,
      "IsUsed": true,
      "Order": 3
    },
    {
      "Day": "Thursday",
      "StartTime": "07:00",
      "EndTime": "16:30",
      "Duration": 30,
      "IsUsed": true,
      "Order": 4
    },
    {
      "Day": "Friday",
      "StartTime": "07:00",
      "EndTime": "16:30",
      "Duration": 30,
      "IsUsed": true,
      "Order": 5
    },
    {
      "Day": "Saturday",
      "StartTime": "07:00",
      "EndTime": "11:30",
      "Duration": 30,
      "IsUsed": true,
      "Order": 6
    },
    {
      "Day": "Sunday",
      "StartTime": "07:00",
      "EndTime": "16:30",
      "Duration": 30,
      "IsUsed": false,
      "Order": 0
    }
  ]

function loadQuickBookingWorkingByWorkingHours() {
    $('.register-service-date-of-week-booking').empty();
    $('.register-service-working-time-booking').empty();
    let workingDayHTML = '';

    let curr = new Date; // get current date
    let firstDay = getFirstDayOfWeek(curr)
    console.log('firstDay',firstDay);
    for (let i = 2; i <= 8; i++) {
        const lastDay = new Date(firstDay);
        lastDay.setDate(lastDay.getDate() + i - 2);
        lastDay.setHours(0);
        lastDay.setMinutes(0);
        lastDay.setSeconds(0);

        let startTime = new Date(lastDay);
        let endTime = new Date(lastDay);

        startTime.setHours(0);
        startTime.setMinutes(0);
        startTime.setSeconds(0);
        endTime.setHours(23);
        endTime.setMinutes(59);
        endTime.setSeconds(59);

        workingDayHTML += `
            <div class="day-of-week-item-booking"
                data-startTime="` + startTime + `"
                data-endTime="` + endTime + `"
                data-slot="30"
                data-date="` + lastDay + `"
                onclick="selectedQuickBookingWorkingDay(this)">
                <button class="btn-custom select-date-of-week-booking" tabindex="0" type="button">
                    <div class="d-flex flex-column"><span>` + (i == 1 || i == 8 ? "CN" : "TH " + i) + `</span><span class="date-time">` + lastDay.getDate() + `</span></div>
                </button>
            </div>
        `;
    }

    $('.register-service-date-of-week-booking').append(workingDayHTML);
}

function loadQuickBookingWorkingHours() {
    $('.register-service-date-of-week-booking').empty();
    $('.register-service-working-time-booking').empty();
    let workingDayHTML = '';
    let today = new Date(); // ngày hôm nay
    // Mảng chứa 7 ngày (hôm nay và 6 ngày sau)
    const days = [];
    for (let i = 0; i < 11; i++) {
        const day = new Date(today);
        day.setDate(today.getDate() + i);
        days.push({
            date: day, 
            startTime: i == 0 ? '12:00' : workingHours.find(item => item.Order == day.getDay()).StartTime, //nếu day = today thì lấy start time bắt đầu từ 12h00
            endTime: workingHours.find(item => item.Order == day.getDay()).EndTime,
            dayOfWeek: day.getDay(),
            dayName: day.getDay() === 0 ? "CN" : "TH " + (day.getDay() + 1)
        });
    }

    
    days.forEach(day => {
        let startTime = new Date(day.date);
        let endTime = new Date(day.date);
        var getStartTime = day.startTime.split(':');
        var getEndTime = day.endTime.split(':');
        startTime.setHours(getStartTime[0], getStartTime[1], 0, 0);
        endTime.setHours(getEndTime[0], getEndTime[1], 0, 0);

        // Thêm class active cho ngày hôm nay
        const isToday = day.date.getDate() === today.getDate();
        const buttonClass = isToday ? 'btn-custom select-date-of-week-booking active' : 'btn-custom select-date-of-week-booking';

        workingDayHTML += `
            <div class="day-of-week-item-booking"
                data-startTime="${startTime.toISOString()}"
                data-endTime="${endTime.toISOString()}"
                data-slot="30"
                data-date="${day.date.toISOString()}"
                onclick="selectedQuickBookingWorkingDay(this)">
                <button class="${buttonClass}" tabindex="0" type="button">
                    <div class="d-flex flex-column">
                        <span>${day.dayName}</span>
                        <span class="date-time">${day.date.getDate()}</span>
                    </div>
                </button>
            </div>
        `;
    });

    $('.register-service-date-of-week-booking').append(workingDayHTML);
}



function selectedQuickBookingWorkingDay(that) {
    let startTime = new Date($(that).data('starttime'));
    let endTime = new Date($(that).data('endtime'));
    let slot = parseInt($(that).data('slot'));

    $('.register-service-working-time-booking').empty();

    $('.day-of-week-item-booking').removeClass('active');
    $(that).addClass('active');

    let workingTime = '';

    while (startTime.getTime() - endTime.getTime() < 0) {
        // remove hour 11:00 until 13:30
        if(startTime.getHours() == 11 || startTime.getHours() == 12 || startTime.getHours() == 13) {
            startTime.setHours(startTime.getHours() + 1);
            continue;
        }
        workingTime += `
        <div class="working-time-booking" onclick="selectedQuickBookingWorkingHour(this)" data-time="` + startTime + `">
            <button class="btn-custom select-working-time-booking" tabindex="0" type="button">` + startTime.getHours().toString().padStart(2, '0') + ':' + startTime.getMinutes().toString().padStart(2, '0') + `</button>
        </div>`;

        startTime.setTime(startTime.getTime() + (slot * 60 * 1000));
    }
    //start time : Thu Mar 06 2025 05:00:00 GMT+0700 (Indochina Time)
    //convert 
    $('.register-service-working-time-booking').append(workingTime);
}

function selectedQuickBookingWorkingHour(that) {
    $('.working-time-booking').removeClass('active');
    $(that).addClass('active');
}

function onShowQuickBookingModal(element, serviceId, doctorId) {
    loadQuickBookingWorkingHours();
    loadQuickBookingServices(serviceId);
    loadQuickBookingDoctors(doctorId);
    resetQuickBookingForm(serviceId, doctorId);
    $(element).modal();
}

function resetQuickBookingForm(serviceId, doctorId) {
    $('#bookingForm').show();
    $('#quickBookingBtn').show();
    $('#bookingSuccessResult').hide();
    if(serviceId == null) {
        $('#serviceSelect').val('').trigger('change');
    }
    if(doctorId == null) {
        $('#doctorSelect').val('').trigger('change');
    }
    $('#bookingTime').val('');
    $('#bookingName').val('');
    $('#bookingPhone').val('');
    $('#bookingContent').val('');
    $('#bookingDate').val('');
    $('#bookingIdNumber').val('');
    $('#bookingBirthYear').val('0');
    $('#bookingGender').val('0');
    $('#bookingAddress').val('');
}

function onBooking() {
    grecaptcha.ready(function() {
        grecaptcha.execute('6Lc2hnMrAAAAAPEShnPHp26llLnQdlv-WyyqEaAf', {action: 'submit'}).then(function(token) {
            // Lưu token vào input hidden
            document.getElementById('g-recaptcha-response').value = token;
            processBooking();
        });
    });
}

function processBooking() {
    var serviceId = $('#serviceSelect').val();
    var doctorId = $('#doctorSelect').val();
    var bookingName = $('#bookingName').val();
    var bookingPhone = $('#bookingPhone').val();
    var bookingContent = $('#bookingContent').val();
    var bookingDateStr = $('#bookingDate').val();
    var userId = $('#quickBookingUserId').data('userid');

    var bookingIdentityNumberOrPassport = $('#bookingIdNumber').val();
    var bookingYearOfBirth = $('#bookingBirthYear').val();
    var bookingGender = $('#bookingGender').val();
    var bookingAddress = $('#bookingAddress').val();
    var ipAddress = '';
    // Get IP address first
    $.getJSON('https://api.ipify.org?format=json', function(data) {
        console.log('data', data);
        ipAddress = data.ip;
        console.log('ipAddress', ipAddress);
        // Get log information
        var logInfo = {
            userAgent: navigator.userAgent,
            platform: navigator.platform,
            language: navigator.language,
            screenWidth: window.screen.width,
            screenHeight: window.screen.height,
            timestamp: new Date().toISOString(),
            url: window.location.href,
            referrer: document.referrer,
        };

        if(bookingDateStr == '') {
            toastNoti('error', 'Lỗi', 'Vui lòng chọn ngày khám');
            return;
        }
        // Chuyển đổi chuỗi ngày giờ từ dd/MM/yyyy HH:mm sang Date object
        var dateParts = bookingDateStr.split(' ')[0].split('/');
        var timeParts = bookingDateStr.split(' ')[1].split(':');
        
        // Tạo Date object với múi giờ Việt Nam (UTC+7)
        var bookingDate = new Date(
            Date.UTC(
                parseInt(dateParts[2]), // year
                parseInt(dateParts[1]) - 1, // month (0-based)
                parseInt(dateParts[0]), // day
                parseInt(timeParts[0]), // hours
                parseInt(timeParts[1]) // minutes
            )
        );
        //validate
        if(bookingDate < new Date()) {
            toastNoti('error', 'Lỗi', 'Ngày khám không hợp lệ');
            return;
        }
        
        if(bookingName == '') {
            toastNoti('error', 'Lỗi', 'Vui lòng nhập họ tên');
            return;
        }
        if(bookingPhone == '') {
            toastNoti('error', 'Lỗi', 'Vui lòng nhập số điện thoại');
            return;
        }
        if(bookingContent == '') {
            toastNoti('error', 'Lỗi', 'Vui lòng nhập nội dung');
            return;
        }   

        if(bookingIdentityNumberOrPassport == '') {
            toastNoti('error', 'Lỗi', 'Vui lòng nhập số CMND/CCCD');
            return;
        }
        if(bookingYearOfBirth == '0') {
            toastNoti('error', 'Lỗi', 'Vui lòng nhập năm sinh');
        }

        if(bookingGender == '0') {
            toastNoti('error', 'Lỗi', 'Vui lòng chọn giới tính');
        }
        
        $.ajax({
            url: '/home/onPostQuickBooking',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(
                { 
                    Note: bookingContent,
                    DoctorId: doctorId == '' ? null : doctorId,
                    ServiceId: serviceId == '' ? null : serviceId,
                    Phone: bookingPhone,
                    FullName: bookingName,
                    RegisterTime: bookingDate,
                    UserId: userId == '' ? null : userId,
                    IdentityNumberOrPassport: bookingIdentityNumberOrPassport,
                    YearOfBirth: bookingYearOfBirth,
                    Gender: bookingGender,
                    Address: bookingAddress,
                    LogInfomation: JSON.stringify(logInfo),
                    IpAddress: ipAddress,
                    Token:  document.getElementById('g-recaptcha-response').value
                }
            ),
            success: function(result) {
                if(result.success) {
                    $('#bookingForm').hide();
                    $('#quickBookingBtn').hide();
                    $('#bookingSuccessResult').show();
                }else{
                    toastNoti('error', 'Lỗi', result.message);
                }
            },
            error: function(err) {
                console.error('Error:', err);
            }
        });
    })
}

function loadQuickBookingServices(serviceId) {
    $.ajax({
        url: '/service/getAllService',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            skip: 0,
            take: 100
        }),
        success: function(result) {
            console.log('Service result:', result);
            const serviceSelect = $('#serviceSelect');
            serviceSelect.empty().append('<option value="">Chọn dịch vụ</option>');
            
            if (result && result.items) {
                result.items.forEach(service => {
                    if(serviceId != null && serviceId != service.id) {
                        return;
                    }
                    const description = service.description ? service.description.substring(0, 30) + '...' : '';
                    const gender = service.gender === 1 ? 'Nam' : service.gender === 2 ? 'Nữ' : 'Nam/Nữ';
                    const ageRange = `${service.minimumAge || 0} - ${service.maximumAge || 100}`;
                    const charge = service.charges ? service.charges.toLocaleString('vi-VN') : '0';
                    
                    const optionHtml = `
                        <option value="${service.id}" ${serviceId == service.id ? 'selected' : ''} data-content="
                            <div class='service-option'>
                                <img src='${service.imageUrl || '/img/default-service.png'}' class='service-avatar' alt='${service.name}'>
                                <div class='service-info'>
                                    <div class='service-left'>
                                        <div class='service-name'>${service.name}</div>
                                        <div class='service-description'>
                                            <i class='fas fa-info-circle info-icon'></i>${description}
                                        </div>
                                        <div class='service-gender'>
                                            <i class='fas fa-${service.gender === 1 ? 'mars' : service.gender === 2 ? 'venus' : 'venus-mars'} info-icon'></i>${gender}
                                        </div>
                                    </div>
                                    <div class='service-right'>
                                        <div class='service-charge'>${charge} VNĐ</div>
                                        <div class='service-views'>
                                            <i class='fas fa-eye info-icon'></i>${service.views || 0}
                                        </div>
                                        <div class='service-age'>
                                            <i class='fas fa-user info-icon'></i>${ageRange}
                                        </div>
                                    </div>
                                </div>
                            </div>
                        ">
                            ${service.name}
                        </option>
                    `;
                    serviceSelect.append(optionHtml);
                });
            }
            
            // Khởi tạo bootstrap-select
            serviceSelect.selectpicker({
                width: '100%',
                liveSearch: true
            });
        },
        error: function(err) {
            console.error('Lỗi khi tải dịch vụ:', err);
        }
    });
}

function loadQuickBookingDoctors(doctorId) {
    $.ajax({
        url: '/doctor/getAllDoctor',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            skip: 0,
            take: 100
        }),
        success: function(result) {
            console.log('Doctor result:', result);
            const doctorSelect = $('#doctorSelect');
            doctorSelect.empty().append('<option value="">Chọn bác sĩ</option>');
            
            if (result && result.items) {
                result.items.forEach(doctor => {
                    if(doctorId != null && doctorId != doctor.user.id) {
                        return;
                    }
                    const specialties = doctor.specialties.map(s => s.name).join(' - ');
                    const avatarUrl = doctor.user.avatarURL || '/img/default-avatar.png';
                    
                    const optionHtml = `
                        <option value="${doctor.user.id}" ${doctorId == doctor.user.id ? 'selected' : ''} data-content="
                            <div class='doctor-option'>
                                <div class='doctor-info'>
                                    <div class='doctor-name'>${doctor.doctorInfo.doctorName}</div>
                                    <div class='doctor-specialties'>${specialties}</div>
                                    <div class='doctor-schedule'></div>
                                </div>
                            </div>
                        ">
                            ${doctor.doctorInfo.doctorName}
                        </option>
                    `;
                    doctorSelect.append(optionHtml);
                });
            }
            
            // Khởi tạo bootstrap-select
            doctorSelect.selectpicker({
                width: '100%',
                liveSearch: true
            });
        },
        error: function(err) {
            console.error('Lỗi khi tải bác sĩ:', err);
        }
    });
}
$(document).ready(function() {
    // Khởi tạo flatpickr với giá trị mặc định
    const now = new Date();
    const defaultDate = new Date(now.getTime() + 30 * 60000); // Thêm 30 phút vào thời gian hiện tại
    
    const fp = flatpickr("#bookingDate", {
        enableTime: true,
        dateFormat: "d/m/Y H:i",
        minDate: "today",
        time_24hr: true,
        locale: "vi",
        defaultDate: defaultDate,
        onChange: function(selectedDates, dateStr, instance) {
            // Đảm bảo giá trị luôn được cập nhật
            if (selectedDates.length > 0) {
                $('#bookingDate').val(dateStr);
            }
        }
    });

    // Set giá trị ban đầu
    const day = String(defaultDate.getDate()).padStart(2, '0');
    const month = String(defaultDate.getMonth() + 1).padStart(2, '0');
    const year = defaultDate.getFullYear();
    const hours = String(defaultDate.getHours()).padStart(2, '0');
    const minutes = String(defaultDate.getMinutes()).padStart(2, '0');
    
    $('#bookingDate').val(`${day}/${month}/${year} ${hours}:${minutes}`);
});
