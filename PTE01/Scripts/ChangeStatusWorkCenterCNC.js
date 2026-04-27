////var item = {
////    init: function () {
////        item.registerEvents();
////    },
////    registerEvents: function () {
        $('.btn-setSTWC').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var idwc = btn.data('idwc');
            var status = btn.data('status');
            var stype = btn.data('stype');
            var snote = btn.data('snote');
            $.ajax({
                url: "/mWorkCenter/ChangeStatusCNC",
                data: { idwc: idwc, status: status, stype: stype, snote:snote },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    location.reload();
                }                
            });
            location.reload();           
        });
//    }
//}
//item.init();