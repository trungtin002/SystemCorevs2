var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-editSchedule').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var id = btn.data('id');
            var staff = btn.data('staff');
            var deadline = btn.data('deadline');
            $.ajax({
                url: "/CMMSCategory/EditSchedule",
                data: { id: id, staff: staff, deadline: deadline },
                dataType: "json",
                type: "POST",
                success: function (response) {
                   
                }
            });
            window.location.reload();
        });
    }
}
item.init();