var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-duyetnghi').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/ProposalLeave/Approval",
                data: { id: id },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    window.location = window.location.href;
                }
            });
           
        });
        $('.btn-tuchoinghi').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            $.ajax({
                url: "/ProposalLeave/Refuse",
                data: { id: id },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    window.location = window.location.href;
                }
            });
           
        });
    }
}
item.init();