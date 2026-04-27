var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-deleteckho').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');

            $.ajax({
                url: "/WarehouseTransaction/DeleteChuyenKho",
                data: { id: id},
                dataType: "text",
                type: "POST",
                success: function (response) {
                    
                    console.log(response);
                    window.location = '/WarehouseTransaction/ViewListTrans';
                }
            });
        });
    }
}
item.init();