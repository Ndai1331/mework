(function ($) {
    'use strict';
    $(document).on('ready', function () {
        $('.top-banner-carousel').owlCarousel({
            loop: true,
            nav: false,
            dots: false,
            autoplay: true,
            items: 1,
            navText: [
                "<i class='fa fa-angle-left'></i>",
                "<i class='fa fa-angle-right'></i>"
            ],
            animateIn: 'fadeIn',
            animateOut: 'fadeOut'
        });





        $('.btn-check-password').on('click', function (e) {
            e.preventDefault();

            let data = {
                    UserName: $('#usrnameCheck').val(),
                    Password: $('#pwdCheck').val(),
                }

                $.ajax({
                    url: '/auth/sign-in',
                    type: 'POST',
                    data: JSON.stringify(data),
                    contentType: 'application/json',
                    success: function (data) {
                        //remove hidden attribute
                        const divLichSu = $('#lichSuKhamChuaBenhDiv');
                        divLichSu.attr('hidden', false);

                        //remove hidden attribute
                        const checkPasswordDiv = $('#checkPasswordDiv');
                        checkPasswordDiv.attr('hidden', true);
                    },
                    failure: function (response) {
                        toastNoti('error', '', response.responseText);
                    },
                    error: function (response) {
                        toastNoti('error', '', response.responseText);
                    }
                });
        });



        $('#patientAvatar').on('change', function (e) {
            let formData = new FormData();
            let file = $('#patientAvatar').prop('files')[0];

            if (file != null) {
                let reader = new FileReader();
                reader.onload = function (e) {
                    $('#previewAvatar').attr('src', e.target.result);
                }

                reader.readAsDataURL(file);

                formData.append("file", file, file.name)

                $.ajax({
                    url: '/patient/upload-file',
                    type: 'POST',
                    contentType: 'application/json',
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (data) {
                        let updateUser = {
                            avatarURL: data.url,
                            isOnLyUpdateAvatar: true
                        };

                        $.ajax({
                            url: '/patient/update',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify(updateUser),
                            dataType: 'json',
                            success: function (data) {
                                if (data != null)
                                    toastNoti('success', '', 'Cập nhật thành công');
                            },
                            failure: function (response) {
                                toastNoti('error', '', response.responseText);
                            },
                            error: function (response) {
                                toastNoti('error', '', response.responseText);
                            }
                        });
                    },
                    failure: function (response) {
                        toastNoti('error', '', response.responseText);
                    },
                    error: function (response) {
                        toastNoti('error', '', response.responseText);
                    }
                });
            }
        });

        loadProvince();
        loadDistrictByProvinceId();
        loadWards();

        $('.gioi-tinh .dropdown-menu li').on('click', function () {
            let getText = $(this).text();
            let getValue = $(this).data('value');
            $('.gioi-tinh .dropdown-select .btn-content').text(getText);
            $('.gioi-tinh .dropdown-select').data('selected', getValue == '' ? null : getValue);
        });

        $("#dateOfBird").datepicker({
            dateFormat: "dd/mm/yy"
        });
    });
})(jQuery); // End jQuery

function updatePatient() {
    if (!validateUpdateData())
        return;

    let data = {
        firstName: $('#firstName').val(),
        lastName: $('#lastName').val(),
        citizenIDNumber: $('#cityNo').val(),
        dOB: $('#dateOfBird').val(),
        gender: $('.gioi-tinh .dropdown-select').data('selected'),
        email: $('#email').val(),
        provinceId: $('.province .dropdown-select').data('selected') != '' ? $('.province .dropdown-select').data('selected') : null,
        districtId: $('.district .dropdown-select').data('selected') != '' ? $('.district .dropdown-select').data('selected') : null,
        wardId: $('.ward .dropdown-select').data('selected') != '' ? $('.ward .dropdown-select').data('selected') : null,
        address: $('#address').val(),
    };

    $.ajax({
        url: '/patient/update',
        type: 'POST',
        data: JSON.stringify(data),
        contentType: 'application/json',
        dataType: 'json',
        success: function (data) {
            if (data.message != null && data.message != '') {
                toastNoti('error', '', data.message);
            } else {
                toastNoti('success', '', 'Cập nhật thành công');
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

function onChangeAvatar(that) {
    let userCode = $(that).data('usercode');
    if (userCode == null || userCode == '')
        logon();
    else
        $('#patientAvatar').trigger('click');
}

function loadProvince() {
    let provinceData = {
        take: 999,
        countryCode: 'VIETNAM'
    };

    let provinceHtml = '<li data-value="">Chọn Tỉnh/Thành phố</li>';
    $('.province .dropdown-menu').html(provinceHtml);

    $.ajax({
        url: '/Province/GetPostsPanel',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(provinceData),
        dataType: 'json',
        success: function (data) {
            $.each(data, function (i, v) {
                provinceHtml += '<li data-value="' + v.id + '">' + v.name + '</li>';
            });

            $('.province .dropdown-menu').html(provinceHtml);

            $('.province .dropdown-menu li').on('click', function () {
                let getText = $(this).text();
                let getValue = $(this).data('value');
                $('.province .dropdown-select .btn-content').text(getText);
                $('.province .dropdown-select').data('selected', getValue == '' ? null : getValue);

                $('.district .dropdown-select .btn-content').text('Chọn Quận/Huyện');
                $('.district .dropdown-select').data('selected', null);

                $('.ward .dropdown-select .btn-content').text('Chọn Phường/Xã');
                $('.ward .dropdown-select').data('selected', null);

                loadDistrictByProvinceId();
            });
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}

function loadDistrictByProvinceId() {
    let districtHtml = '<li data-value="">Chọn Quận/Huyện</li>';
    $('.district .dropdown-menu').html(districtHtml);

    $.ajax({
        url: '/District/GetDistrictByProvinceId?provinceId=' + $('.province .dropdown-select').data('selected'),
        type: 'GET',
        contentType: 'application/json',
        dataType: 'json',
        success: function (data) {
            $.each(data, function (i, v) {
                districtHtml += '<li data-value="' + v.id + '">' + v.name + '</li>';
            });

            $('.district .dropdown-menu').html(districtHtml);

            $('.district .dropdown-menu li').on('click', function () {
                let getText = $(this).text();
                let getValue = $(this).data('value');
                $('.district .dropdown-select .btn-content').text(getText);
                $('.district .dropdown-select').data('selected', getValue == '' ? null : getValue);

                $('.ward .dropdown-select .btn-content').text('Chọn Phường/Xã');
                $('.ward .dropdown-select').data('selected', null);

                loadWards();
            });
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}

function loadWards() {
    let wardData = {
        take: 999,
        districtId: $('.district .dropdown-select').data('selected') != '' ? $('.district .dropdown-select').data('selected') : null,
        provinceId: $('.province .dropdown-select').data('selected') != '' ? $('.province .dropdown-select').data('selected') : null
    };

    let wardHtml = '<li data-value="">Chọn Phường/Xã</li>';
    $('.ward .dropdown-menu').html(wardHtml);

    $.ajax({
        url: '/Ward/GetWardByFilter',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(wardData),
        dataType: 'json',
        success: function (data) {
            $.each(data, function (i, v) {
                wardHtml += '<li data-value="' + v.id + '">' + v.name + '</li>';
            });

            $('.ward .dropdown-menu').html(wardHtml);

            $('.ward .dropdown-menu li').on('click', function () {
                let getText = $(this).text();
                let getValue = $(this).data('value');
                $('.ward .dropdown-select .btn-content').text(getText);
                $('.ward .dropdown-select').data('selected', getValue == '' ? null : getValue);
            });
        },
        failure: function (response) {
            toastNoti('error', '', response.responseText);
        },
        error: function (response) {
            toastNoti('error', '', response.responseText);
        }
    });
}

function validateUpdateData() {
    if ($('#firstName').val() == '') {
        toastNoti('error', '', 'Họ và tên đệm là bắt buộc!');
        return false;
    }
    if ($.isNumeric($('#firstName').val().charAt(0))) {
        toastNoti('error', '', 'Họ và tên đệm không thể bắt đầu từ ký tự số!');
        return false;
    }
    if ($('#firstName').val().length < 2) {
        toastNoti('error', '', 'Họ và tên đệm không được ít hơn 2 ký tự!');
        return false;
    }
    if ($('#lastName').val() == '') {
        toastNoti('error', '', 'Tên là bắt buộc!');
        return false;
    }
    if ($.isNumeric($('#lastName').val().charAt(0))) {
        toastNoti('error', '', 'Tên không thể bắt đầu từ ký tự số!');
        return false;
    }
    if ($('#lastName').val().length < 2) {
        toastNoti('error', '', 'Tên không được ít hơn 2 ký tự!');
        return false;
    }
    if ($('#email').val() == '') {
        toastNoti('error', '', 'Email là bắt buộc!');
        return false;
    }
    if ($('#email').val().length > 0 && !/^[\w,.]+@[\w,.]+$/.test($('#email').val())) {
        toastNoti('error', '', 'Email không đúng định dạng!');
        return false;
    }
    if ($('#dateOfBird').val().length == 0) {
        toastNoti('error', '', 'Ngày sinh là bắt buộc!');
        return false;
    }
    if ($('#dateOfBird').val().length > 0 && !/^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$/.test($('#dateOfBird').val())) {
        toastNoti('error', '', 'Ngày không đúng định dạng!');
        return false;
    }
    if ($('.gioi-tinh .dropdown-select').data('selected') == null) {
        toastNoti('error', '', 'Giới tính là bắt buộc!');
        return false;
    }

    return true;
} 