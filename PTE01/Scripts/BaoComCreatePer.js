var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.addMonAn').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);           
            var pabuoi = btn.data('pabuoi');
            var pamon = btn.data('pamon');
            var pangay1 = btn.data('pangay1');
            var pangay2 = btn.data('paNgay2');
            $.ajax({
                url: "/PTE_baocom/CreatePer",
                data: { pabuoi: pabuoi, pamon: paMon, pangay1: pangay1, pangay2: pangay2 },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    window.location = '/PTE_baocom/Personal'; 
                }
            });
           

        });
    }
}
item.init();