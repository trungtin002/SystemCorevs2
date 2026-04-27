var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-operpendding').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/CRMQuotation/ChangeOperPendding",
                data: { id: id },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    if (response.status == true) {
                        btn.html("<span class='fa fa-pause-circle-o fa-3x'></span>");
                    }
                    else {
                        btn.html("<span class='fa fa-play fa-3x'></span>");
                    }
                }
            });
        });
    }
}
item.init();