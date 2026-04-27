var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.updateCenterLineRecord').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var idh = btn.data('idh');
            var actual = btn.data('actual');
            var note = btn.data('note');
            var result = btn.data('result');
            $.ajax({
                url: "/CenterLine/InsertRecord",
                data: { id: id, idh: idh, actual: actual, note: note, result: result },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    $('#div_' + id).hide();
                }
            }); 
        });
    }
}
item.init();