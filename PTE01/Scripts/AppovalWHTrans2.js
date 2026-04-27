var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-approval').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/WarehouseTransaction/Approval",
                data: { id: id },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);                   
                        window.location = '/WarehouseTransaction/ViewMyisReceiver';                    
                }
            });
        });
    }
}
item.init();