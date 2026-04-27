var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.changeappr').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/OverTime/ChangeAproval",
                data: { id: id},
                dataType: "Json",
                type: "POST",
                success: function (response) {
                    if (response.status == true) {
                        btn.html("<span class='fa fa-check-circle-o fa-2x' style='color: #0cb583;font-size: 30px;'></span>");
                    }
                    if (response.status == false) {
                        btn.html("<span class='fa fa-times-circle-o fa-2x' style='color: #f90d0d;font-size: 30px;'></span>");
                    }
                }
            });
        });
    }
}
item.init();