$(function () {
    $('.loai-link').on('click', function (e) {
        if ($('#danhsach').length === 0) return;
        e.preventDefault();
        var link = $(this);

        $.get(link.data('url'), function (html) {
            $('#danhsach').html(html);
            $('#tieude').text(link.data('ten'));
            $('.menu li').removeClass('active'); 
            link.parent().addClass('active');
            
        });
    });
});