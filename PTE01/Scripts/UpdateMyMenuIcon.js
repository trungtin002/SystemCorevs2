var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.add-menuicon').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/MenuIcon/AddMyMenu",
                data: { id: id },
                dataType: "text",
                type: "POST",
                success: function (response) {
                }
            });
            window.location = '/MenuIcon/Edit/';

        });
    }
}
item.init();

var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.remove-menuicon').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/MenuIcon/RemoveMyMenu",
                data: { id: id },
                dataType: "text",
                type: "POST",
                success: function (response) {
                }
            });
            window.location = '/MenuIcon/Edit/';

        });
    }
}
item.init();
