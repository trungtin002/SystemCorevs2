var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.updateP5SZone').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var name = btn.data('name');
            var img = btn.data('img');
            var sta = btn.data('sta');
            var type = btn.data('type');
            var area = btn.data('area');
            $.ajax({
                url: "/P5S/UpdateZone",
                data: { id: id, name: name, img: img, sta: sta, type: type, area: area },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    window.location = '/P5S/EditArea/' + area;

                }
            });
           

        });
       
    }
}
item.init();