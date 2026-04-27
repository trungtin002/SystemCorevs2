function DeleteDept(id) {
    if (confirm("Xoá bộ phận?")) {
        var IDContent = document.getElementById("ID").value;
        $.ajax({
            url: "/BOSContent/DelDept",
            data: { IDContent: IDContent, id: id },
            dataType: "text",
            type: "POST",
            success: function (response) {
                if (response = "True") {
                    document.getElementById("row_" + id).outerHTML = "";
                }
            }
        });
    }
}
function Check() {
    var name = document.getElementById("Name").value;
    if (name == "") {
        event.preventDefault();
        alert("Chưa nhập tên");
    }
}