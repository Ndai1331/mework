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

        $('.highlight-services-items-carousel').owlCarousel({
            loop: true,
            nav: false,
            dots: true,
            autoplay: true,
            margin: 20,
            responsive: {
                0: {
                    items: 1
                },
                620: {
                    items: 2
                },
                990: {
                    items: 1
                }
            },
            navText: [
                "<i class='fa fa-angle-left'></i>",
                "<i class='fa fa-angle-right'></i>"
            ],
        });

        $('.custom_prevService').on('click', function (e) {
            e.preventDefault();

            $('.highlight-services-items-carousel').trigger('prev.owl.carousel');
        });

        $('.custom_nextService').on('click', function (e) {
            e.preventDefault();

            $('.highlight-services-items-carousel').trigger('next.owl.carousel');
        });

        $('.dropdown-button .dropdown-menu li').on('click', function () {
            let getText = $(this).text();
            let getValue = $(this).data("value");
            $('.dropdown-select .btn-content').text(getText);
            $('.dropdown-select').data('selected', getValue);
        });

        $('.service-related-items-carousel').owlCarousel({
            loop: true,
            nav: false,
            dots: true,
            autoplay: true,
            margin: 20,
            responsive: {
                0: {
                    items: 1
                },
                620: {
                    items: 2
                }
            },
            navText: [
                "<i class='fa fa-angle-left'></i>",
                "<i class='fa fa-angle-right'></i>"
            ],
        });
    });
})(jQuery); // End jQuery
