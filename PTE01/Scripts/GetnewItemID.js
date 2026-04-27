var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btn-getID').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var igroup = btn.data('igroup');
            $.ajax({
                url: "/Item/GetnewID",
                data: { igroup: igroup },
                dataType: "text",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    var myjson = JSON.parse(response);
                    console.log(myjson.newid);
                    document.getElementById("ID").value = myjson.newid;
                }
            });

        });
    }
}
item.init();


// function getnewIDItem() {
    
//    var btn = $(this);
//    var igroup = btn.data('igroup');
//    $.ajax({
//        url: "/Item/GetnewID",
//        data: { igroup: igroup },
//        dataType: "text",
//        type: "POST",
//        success: function (response) {
//            console.log(response);
//            var myjson = JSON.parse(response);
//            console.log(myjson.newid);
//            document.getElementById("ID").value = myjson.newid;
//        }
//    });

//}