var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('#AddMaterial').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var jobid = btn.data('jobid');
            var itemid = btn.data('itemid');
            var soluong = btn.data('soluong');
            var ghichu = btn.data('ghichu'); 
            var sumoperation = btn.data('sumoperation');
            $.ajax({
                url: "/RecordMaterial/Create1",
                data: { jobid: jobid, itemid: itemid, soluong: soluong, ghichu: ghichu, sumoperation: sumoperation},
                dataType: "text",
                type: "POST",
                success: function (response) {

                }
            });
        /*    window.reload();*/
            location.reload();

        });
    }
}
item.init();