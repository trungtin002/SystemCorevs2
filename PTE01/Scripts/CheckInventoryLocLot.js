var item = {
    init: function () {
        item.registerEvents();
    },
    registerEvents: function () {
      
        //$('#item_IDWH').change('click', function (e) {
        //    e.preventDefault();
        //    CheckInventory()            
        //});
        $('#abc').change('click', function (e) {
            e.preventDefault();
            CheckInventory()
        });
        //$('#item_IDWH').click( function (e) {
        //    e.preventDefault();
        //    CheckInventory()
        //});
        $('#abc').click( function (e) {
            e.preventDefault();
            CheckInventory()
        });
        function CheckInventory() {
            var IDItem = $('#abc option:selected').val();
            $.ajax({
                url: "/WarehouseTransaction/CheckInventoryInLocLot",
                data: { IDItem: IDItem},
                dataType: "json",
                type: "POST",
                success: function (response) {
                    console.log(response);
                    var lankanListArray = JSON.parse(response.status);
                    $("#invenloclot").find("option").remove();
                    $.each(lankanListArray, function (index, value) {
                        //var hsd = "null";
                        //const d = new Date(this.ExpireLot);
                        //if (this.ExpireLot != null) { hsd = d.getDate() + "/" + (d.getMonth() + 1) + "/" + d.getFullYear(); }

                        ////var hsd = this.ExpireLot.getDate() + "/" + (this.ExpireLot.getMonth() + 1) + "/" + this.ExpireLot.getFullYear();
                        if (this.Amount > 0) {
                            $("#invenloclot").append($("<option></option>").val(this.IDLot).html("Vị trí:" + this.IDLoc + "# Tồn[" + this.Amount + "] - số Lô:" + this.IDLot + "- HSD:" + this.ExpireLot + "- Lô NCC:" + this.IDLotNCC));
                        }
                       
                    });
                }
            });
        };

    }
}
item.init();