var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('#createC').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var idpar = btn.data('idpar');
            var subjectc = btn.data('subjectc');
            var ownerc = btn.data('ownerc');
            var startdatec = btn.data('startdatec');
            var deadlinec = btn.data('deadlinec');
            var notec = btn.data('notec');
            var tab = "tab2";
            $.ajax({
                url: "/Task/CreateCTask",
                data: { idpar: idpar, subjectc: subjectc, ownerc: ownerc, startdatec: startdatec, deadlinec: deadlinec, notec: notec },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    window.location = '/Task/Edit/' + idpar + '?tab=' + tab;
                }
            });
            

        });
    }
}
item.init();