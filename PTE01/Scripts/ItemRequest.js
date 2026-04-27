function CheckName() {
    var name = document.getElementById("Name").value;
    if (name != "") {
        $.ajax({
            url: "/ItemRequest/CheckName",
            data: { name: name },
            dataType: "text",
            type: "POST",
            success: function (response) {
                var ListItem = JSON.parse(response);
                $("#resourceItem").find("tr").remove();
                var body = "";
                $.each(ListItem.ListItem, function (index, value) {
                    body += "<tr>";
                    body += "<td>" + this.ID + "</td>";
                    body += "<td>" + this.Name + "</td>";
                    body += "<td>" + this.Unit + "</td>";
                    body += "<td>" + this.Count + "</td>";
                    body += "<td><img src='" + this.Img + "' style='width: 150px;'></td>";
                    body += "</tr>";
                });
                document.getElementById("countItem").innerHTML = "Danh sách Item có tên gần giống : " + ListItem.Count;
                $("#resourceItem").append(body);
            }
        });
        document.getElementById("checkname").style.display = "none";
        document.getElementById("body2").style.display = "";
        document.getElementById("save").style.display = "";

    }
    else {
        alert("Chưa nhập tên");
    }
}
function Check() {
    if (document.getElementById("Name").value == "") {
        event.preventDefault();
        alert("Chưa nhập tên");
    }
    else if (document.getElementById("UM").value == "") {
        event.preventDefault();
        alert("Chưa chọn đơn vị tính");
    }
    else if (document.getElementById("Type").value == "") {
        event.preventDefault();
        alert("Chưa chọn loại");
    }
}
function changename() {
    document.getElementById("checkname").style.display = "";
    document.getElementById("save").style.display = "none";
}
function RefuseRequest(id) {
    var note = document.getElementById("ApproveNote").value;
    if (confirm("Từ chối yêu cầu?")) {

        $.ajax({
            url: "/ItemRequest/RefuseRequest",
            data: { id: id, note: note },
            dataType: "text",
            type: "POST",
            success: function (response) {
                if (response == "True") {
                    alert("Huỷ thành công");
                    window.location = '/ItemRequest/Index';
                }
                else {
                    alert("Huỷ không thành công");
                    window.location = '/ItemRequest/Index';
                }
            }
        });
    }
}