var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
        $('.btnFindVT').off('click').on('click', function (e) {
            e.preventDefault();
            var btn = $(this);
            var name = $('#tenvt').val();
            var IDLocation = $('#location').val();
            //var type = $('#type').val();
            var QRLocation = $('#location').val();
            var QRMaterial = $('#tenvt').val();
            if (QRLocation == "" || QRMaterial == "") {
                alert("Chưa quét đủ mã QR");                
            }
            else {
                
                $.ajax({
                    url: "/WarehouseTransaction/FindNameQRCode",
                    data: { name: name, IDLocation: IDLocation },
                    dataType: "json",
                    type: "POST",
                    success: function (response) {
                        console.log(response);
                        var lankanListArray = JSON.parse(response.status);
                        if (lankanListArray == null) {
                            $("textarea[id=abc]").val("Mã QR không khớp hoặc vật tư không có trong vị tri");
                        } else {

                            $("textarea[id=abc]").val(lankanListArray.MaterialCode + ":" + lankanListArray.Name + ": -- Còn :" + lankanListArray.Amount + ":" + lankanListArray.DVT + ": Vị trí:" + lankanListArray.NameLocation);
                        }
                    }
                });
            }
        })
    }
};
item.init();