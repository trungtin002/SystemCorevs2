var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.updateMonAn').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var pbuoi = btn.data('pbuoi');
            var pmon = btn.data('pmon');
            var pxoa = btn.data('pxoa');

            $.ajax({
                url: "/PTE_baocom/UpdatePer",
                data: { id: id, pbuoi: pbuoi, pmon: pmon, pxoa: pxoa },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    window.location = '/PTE_baocom/Personal';   
                }
            });
           

        });
    }
}
item.init();