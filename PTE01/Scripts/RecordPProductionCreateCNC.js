var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {       

        $('.btn-setOKWC').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var slok = btn.data('slok');
            $.ajax({
                url: "/RecordProduction/CreateOKCNC",
                data: { id: id, slok: slok },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    location.reload();
                }
            });
            location.reload();
        });



    }
}
item.init();