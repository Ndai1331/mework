(function ($) {
    'use strict';
    $(document).on('ready', function () {
        loadDoctorPanel(0);
    });
})(jQuery); // End jQuery

function prevPage(page) {
    if ($('.post-prev').hasClass('disabled'))
        return;

    let currentPage = '#page-' + page;
    $('.pagination .active').removeClass('active');
    $(currentPage).addClass('active');

    let skip = (page - 1) * take;

    loadDoctorPanel(skip);
}

function goToPage(page) {
    let currentPage = '#page-' + page;
    $('.pagination .active').removeClass('active');
    $(currentPage).addClass('active');

    let skip = (page - 1) * take;

    loadDoctorPanel(skip);
}

function nextPage(page) {
    if ($('.post-next').hasClass('disabled'))
        return;

    let currentPage = '#page-' + page;
    $('.pagination .active').removeClass('active');
    $(currentPage).addClass('active');

    let skip = (page - 1) * take;

    loadDoctorPanel(skip);
}

function loadDoctorPanel(skip) {
    let data = {
        skip: skip,
        take: take,
        filterText: $('#search-keyword').val(),
        filterEnum: $('.dropdown-select').data('selected')
    }

    $.ajax({
        url: '/doctor/getDoctorsPanel',
        type: 'POST',
        data: JSON.stringify(data),
        dataType: 'html',
        contentType: 'application/json',
        success: function (data) {
            if (data) {
                $('#service-panel').html(data);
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