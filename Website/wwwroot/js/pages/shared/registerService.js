(function ($) {
    "use strict";
    $(document).on('ready', function () {
        $('#bookAppointment').on('shown.bs.modal', function () {
            switch (typeBooking) {
                case 1:
                    loadBookingServiceDetail(serviceId);
                    break;
                default:
                    loadBookingServicePanel(0);
                    break;
            }
        });
        $('#bookAppointment').on('hidden.bs.modal', function () {
            $('#loadBookingAppointment').empty();
        });
    });
})(jQuery); // End jQuery

let doctorId = '';
let serviceId = '';
let typeBooking = 0;

function registerService(that) {
    let userId = $(that).data('userid');

    if (userId != null && userId != '') {
        typeBooking = 1;
        $('.register-service-date-of-week').empty();
        $('.register-service-working-time').empty();
        $('.doctor-list').empty();

        serviceId = $(that).data('serviceid');

        if ($('#bookAppointment').hasClass('in')) {
            loadBookingServiceDetail(serviceId);
        }
        else
            $('#bookAppointment').modal();
    }
    else {
        logon();
    }
}

function bookAppointment(that) {
    let userId = $(that).data('userid');
    doctorId = $(that).data('doctorid');
    $('.booking-appointment').empty();

    if (userId != null && userId != '') {
        typeBooking = 0;
        $('#bookAppointment').modal();
    }
    else {
        logon();
    }
}

function loadBookingServiceDetail(serviceId) {
    $('#loadBookingAppointment').empty();

    $.ajax({
        url: '/service/getServicesDetailForBookingAppointment/' + serviceId,
        type: 'GET',
        contentType: 'application/json',
        dataType: 'html',
        success: function (data) {
            if (data) {
                $('#loadBookingAppointment').append(data);
            }

            $('#loadBookingAppointment').find('div.modal-header').slideDown('fast');
            $('#loadBookingAppointment').find('div.modal-body').slideDown('slow');
            $('#loadBookingAppointment').find('div.modal-footer').slideDown('slow');

            loadListDoctors(serviceId);
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}

function loadListDoctors(serviceId) {
    $('.register-service .doctor-list').empty();
    let doctorsHTML = '';

    $.ajax({
        url: '/service/getDoctorByServiceId/' + serviceId,
        type: 'GET',
        dataType: 'json',
        contentType: 'application/json',
        success: function (data) {
            if (data) {
                $.each(data, (i, v) => {
                    doctorsHTML += `
                            <div class="register-doctor-item` + (v.doctorId == doctorId ? ' active' : '') + `" onclick="selectedDoctor(this)" data-doctorId="` + v.doctorId + `">
                                <div class="doctor-avatar">
                                    <img src="` + v.doctorAvatarUrl + `" alt="">
                                </div>
                                <span class="doctor-name">` + v.doctorName + `</span>
                            </div>
                        `;
                });

                $('.register-service .doctor-list').append(doctorsHTML);

                loadDoctorWorkingHours(doctorId);
            }
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}

function loadDoctorWorkingHours(doctorId) {
    $('.register-service-date-of-week').empty();
    $('.register-service-working-time').empty();
    let workingDayHTML = '';

    $.ajax({
        url: '/service/getDoctorWorkingHour/' + doctorId,
        type: 'GET',
        dataType: 'json',
        contentType: 'application/json',
        success: function (data) {
            if (data) {
                let curr = new Date; // get current date
                let firstDay = getFirstDayOfWeek(curr)

                for (let i = 2; i <= 8; i++) {
                    const lastDay = new Date(firstDay);
                    lastDay.setDate(lastDay.getDate() + i - 2);
                    lastDay.setHours(0);
                    lastDay.setMinutes(0);
                    lastDay.setSeconds(0);

                    let startTime = new Date(lastDay);
                    let endTime = new Date(lastDay);

                    let tmp = data.find(x => x.daysOfWeek == i);
                    if (tmp != null) {
                        let tmpStartDate = new Date(tmp.startTime);
                        let tmpEndDate = new Date(tmp.endTime);

                        startTime.setHours(tmpStartDate.getHours());
                        startTime.setMinutes(tmpStartDate.getMinutes());
                        startTime.setSeconds(tmpStartDate.getSeconds());
                        endTime.setHours(tmpEndDate.getHours());
                        endTime.setMinutes(tmpEndDate.getMinutes());
                        endTime.setSeconds(tmpEndDate.getSeconds());

                        workingDayHTML += `
                            <div class="day-of-week-item"
                                data-startTime="` + startTime + `"
                                data-endTime="` + endTime + `"
                                data-slot="` + (tmp.slot > 0 ? tmp.slot : 30) + `"
                                data-date="` + lastDay + `"
                                onclick="selectedWorkingDay(this)">
                                <button class="btn-custom select-date-of-week" tabindex="0" type="button">
                                    <div class="d-flex flex-column"><span>` + (tmp.daysOfWeek == 1 || tmp.daysOfWeek == 8 ? "CN" : "TH " + tmp.daysOfWeek) + `</span><span class="date-time">` + lastDay.getDate() + `</span></div>
                                </button>
                            </div>
                        `;
                    }
                    else {
                        workingDayHTML += `
                            <div class="day-of-week-item"
                                data-startTime=""
                                data-endTime=""
                                data-slot=""
                                data-date="` + lastDay + `"
                                onclick="selectedWorkingDay(this)">
                                <button class="btn-custom select-date-of-week" tabindex="0" type="button">
                                    <div class="d-flex flex-column"><span>` + (i == 8 ? "CN" : "TH " + i) + `</span><span class="date-time">` + lastDay.getDate() + `</span></div>
                                </button>
                            </div>
                        `;
                    }
                }

                $('.register-service-date-of-week').append(workingDayHTML);
            }
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}

function selectedDoctor(that) {
    $('.register-service .register-doctor-item').removeClass('active');
    $(that).addClass('active');

    loadDoctorWorkingHours($(that).data('doctorid'));
}

function selectedWorkingDay(that) {
    let startTime = new Date($(that).data('starttime'));
    let endTime = new Date($(that).data('endtime'));
    let slot = parseInt($(that).data('slot'));

    $('.register-service-working-time').empty();

    $('.day-of-week-item').removeClass('active');
    $(that).addClass('active');

    let workingTime = '';

    while (startTime.getTime() - endTime.getTime() < 0) {
        workingTime += `
        <div class="working-time" onclick="selectedWorkingHour(this)" data-time="` + startTime + `">
            <button class="btn-custom select-working-time" tabindex="0" type="button">` + startTime.getHours().toString().padStart(2, '0') + ':' + startTime.getMinutes().toString().padStart(2, '0') + `</button>
        </div>`;

        startTime.setTime(startTime.getTime() + (slot * 60 * 1000));
    }

    $('.register-service-working-time').append(workingTime);
}

function selectedWorkingHour(that) {
    $('.working-time').removeClass('active');
    $(that).addClass('active');
}

function registerServiceNow(that) {
    var currTime = new Date();

    let data = {
        patientId: $(that).data('userid'),
        DoctorId: $('.register-service .register-doctor-item.active').data('doctorid'),
        title: $(that).data('servicetitle'),
        totalAmount: parseFloat($(that).data('amount')),
        serviceIds: [$(that).data('serviceid')],
        paymentMethods: parseInt($('input[name="optPayment"]:checked').val()),
        paymentStatus: 0,
        status: 0,
        appointmentNotes: $('#registerServiceNote').val(),
        appointmentDate: new Date($('.working-time.active').data('time') ?? $('.day-of-week-item.active').data('date')),
    }

    var appointmentDate = new Date(data.appointmentDate);

    if (isNaN(appointmentDate)) {
        toastNoti('error', '', 'Bạn chưa chọn thời gian khám.');

        return false;
    }
    if (currTime > appointmentDate) {
        toastNoti('error', '', 'Bạn không thể chọn thời gian hẹn khám nhỏ hơn thời gian hiện tại.');

        return false;
    }

    $.ajax({
        url: '/Appointment/CreateAppointment',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(data),
        dataType: 'json',
        success: function (data) {
            if (data) {
                if (data.url) {
                    window.location.href = data.url;
                }

                if (data.isSuccess) {
                    toastNoti('success', '', 'Đăng ký gói khám thành công.');
                    if (data.message && data.message != '')
                        toastNoti('error', '', data.message);

                    $('#bookAppointment').modal('hide');
                }
                else {
                    toastNoti('error', '', data.message);
                }
            }
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}
