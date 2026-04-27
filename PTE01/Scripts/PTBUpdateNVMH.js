var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.chonnvmh').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var nvmh = btn.data('nvmh');
            $.ajax({
                url: "/ProposalToBuy/UpdateNVMHP",
                data: { id: id, nvmh:nvmh },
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