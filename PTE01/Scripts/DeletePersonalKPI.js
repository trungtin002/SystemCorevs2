var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.deletekpi').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var idkpi = btn.data('idkpi');
            $.ajax({
                url: "/Personal/DeleteKPI",
                data: { idkpi: idkpi },
                dataType: "json",
                type: "POST",
                success: function (response) {
               
                    window.location = '/Personal/Edit2/' + id;
                }
            });
           
        });
    }
}
item.init();