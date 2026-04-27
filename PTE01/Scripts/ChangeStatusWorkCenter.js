var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-setSTWC').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var idwc = btn.data('idwc');
            var status = btn.data('status');
            $.ajax({
                url: "/mWorkCenter/ChangeStatus",
                data: { idwc: idwc, status: status },
                dataType: "json",
                type: "POST",
                success: function (response) {

                }                
            });
            location.reload();           
        });
    }
}
item.init();