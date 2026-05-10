// Darkhwast - Site JavaScript

$(document).ready(function () {

    // Sidebar toggle for mobile
    $('#sidebar-toggle').on('click', function () {
        $('#sidebar').toggleClass('open');
    });

    // Close sidebar when clicking outside on mobile
    $(document).on('click', function (e) {
        if ($(window).width() <= 1024) {
            if (!$(e.target).closest('#sidebar, #sidebar-toggle').length) {
                $('#sidebar').removeClass('open');
            }
        }
    });

    // Auto-dismiss alerts after 5 seconds
    setTimeout(function () {
        $('.alert').fadeOut(300, function () {
            $(this).remove();
        });
    }, 5000);

    // Show validation summary only when it has errors
    $('.validation-summary').each(function () {
        var el = $(this);
        if (el.find('li').length > 0 || el.text().trim().length > 0) { el.show(); }
    });
});
