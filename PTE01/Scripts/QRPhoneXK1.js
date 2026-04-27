var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btnFindVT').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var idloc = $('#vitri').val(); 
            var name = $('#tenvt').val();                
                $.ajax({
                    url: "/WarehouseTransaction/CheckQRPhoneXK1",
                    data: { name: name, idloc: idloc },
                    dataType: "json",
                    type: "POST",
                    success: function (response) {
                        console.log(response);
                        var kqjson = JSON.parse(response.status);
                        if (kqjson == null) {
                            $("textarea[id=abc]").val("Mã QR vật tư không khớp với tồn kho hiện tại");
                            $("#tenvt").val("");
                            $("#tenvt").text("");
                      
                        } else {
                           /* if (confirm("Xác nhận mã đọc được là:"  + kqjson.ItemId)) {*/
                                $("textarea[id=abc]").val(kqjson.ItemId + ":" + kqjson.ItemName + ":" + kqjson.UnitId + ":" + kqjson.listLot + ":" + kqjson.listLoc);
                                $("#btnAddVT").click();
                                $("#tenvt").val("");
                                $("#tenvt").text("");
                            /*}*/

                         

                        }
                    }
                });
        })
    }
};
item.init();