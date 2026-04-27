var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.AddPlanTimeYCBG').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var idoper = btn.data('idoper');
            var startd = btn.data('startd');
            var endd = btn.data('endd');
            var time1 = btn.data('time1');
            var time2 = btn.data('time2');
            $.ajax({
                url: "/CRMQuotation/AddPlanTime",
                data: { idoper: idoper, startd: startd, endd: endd, time1: time1, time2: time2},
                dataType: "text",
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
