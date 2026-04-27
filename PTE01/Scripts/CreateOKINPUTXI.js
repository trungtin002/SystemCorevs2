var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-saveinputxi').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var planid = btn.data('planid');
            var slok = btn.data('slok');
            var maga = btn.data('maga');
            var macau = btn.data('macau');
            var ngayep = btn.data('ngayep');

            $.ajax({
                url: "/RecordProduction/CreateOKINPUTXI",
                data: { planid: planid, slok: slok, maga: maga, macau: macau, ngayep: ngayep },
                dataType: "text",
                type: "POST",
                success: function (response) {


                }
            });           

        });
    }
}
item.init();