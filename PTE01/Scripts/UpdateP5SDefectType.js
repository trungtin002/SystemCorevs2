var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
 
        $('.updateP5SDefectType').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var name = btn.data('name');
            var type = btn.data('type');
            var s1 = btn.data('s1');
            var s2 = btn.data('s2');
            var s3 = btn.data('s3');
            var ord = btn.data('ord');
            var sta = btn.data('sta');
            $.ajax({
                url: "/P5S/UpdateDefectType",
                data: { id: id, name: name, type: type, s1: s1, s2: s2, s3: s3, ord: ord, sta: sta },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    window.location = '/P5S/IndexDefectType';

                }
            });


        });
    }
}
item.init();