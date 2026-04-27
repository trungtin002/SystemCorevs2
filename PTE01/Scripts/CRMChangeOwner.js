var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-changeowner').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var newowner = btn.data('newowner');
            $.ajax({
                url: "/CRMQuotation/ChangeOwner",
                data: { id: id, newowner: newowner },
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