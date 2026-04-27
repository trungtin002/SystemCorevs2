var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
      
        $('#item_IDWH').change('click', function (e) {
            e.preventDefault();
            CheckInventory()            
        });
        $('#abc').change('click', function (e) {
            e.preventDefault();
            CheckInventory()
        });
        $('#item_IDWH').click( function (e) {
            e.preventDefault();
            CheckInventory()
        });
        $('#abc').click( function (e) {
            e.preventDefault();
            CheckInventory()
        });
        function CheckInventory() {
            var IDItem = $('#abc option:selected').val();
            var IDLoc = $('#item_IDWH option:selected').val();
            $.ajax({
                url: "/WarehouseTransaction/CheckInventoryInLocation",
                data: { IDItem: IDItem, IDLoc: IDLoc },
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    $('#tonkho').val(response.status);
                }
            });
        };

    }
}
item.init();