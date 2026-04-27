var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.updatenvmh').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var no = btn.data('no');
            $.ajax({
                url: "/ProposalToBuy/UpdateNVMH",
                data: { id: id, no: no },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);

                    btn.html(" <span>nhân viên MH Phụ trách <i class='fa fa-user-secret' aria-hidden='true'></i>:" + response.status + " </span>");


                }
            });
        });
    }
}
item.init();