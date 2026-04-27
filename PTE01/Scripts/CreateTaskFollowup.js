var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-createP').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var linkid = btn.data('linkid');
            var subject = btn.data('subject');
            var owner = btn.data('owner');
            var deadline = btn.data('deadline');


            $.ajax({
                url: "/Task/CreateFollowup",
                data: { linkid: linkid, subject: subject, owner: owner, deadline: deadline },
                dataType: "text",
                type: "POST",
                success: function (response) {

                }
            });
            window.location.reload();

        });
    }
}
item.init();
