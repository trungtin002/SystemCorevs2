var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.updateCenterLineDetail').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var idh = btn.data('idh');
            var name = btn.data('name');
            var unit = btn.data('unit');
            var lsl = btn.data('lsl');
            var target = btn.data('target');
            var usl = btn.data('usl');
            $.ajax({
                url: "/CenterLine/UpdateDetail",
                data: { id: id, idh: idh, name: name, unit: unit, lsl: lsl, target: target, usl: usl },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    window.location = '/CenterLine/Edit/' + idh;
                }
            }); 
        });
    }
}
item.init();