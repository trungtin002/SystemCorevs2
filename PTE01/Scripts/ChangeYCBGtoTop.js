var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.change-tonow').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/CRMQuotation/ChangeToNow",
                data: { id: id},
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    location.reload();
                }
            });
            
        });
    }
}
item.init();