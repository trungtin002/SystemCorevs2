function Check() {
    if (document.getElementById("LocalWord").value == null || document.getElementById("LocalWord").value == "") {
        alert("Chưa nhập từ địa phương");
        event.preventDefault();
    }
    if (document.getElementById("PTEWord").value == null || document.getElementById("PTEWord").value == "") {
        alert("Chưa nhập từ PTE");
        event.preventDefault();
    }
    if (document.getElementById("Type").value == "") {
        alert("Chưa chọn Cấp độ 1");
        event.preventDefault();
    }
}
function Create() {
    document.getElementById("newword").value = "";
}
function Edit(id) {
    document.getElementById("editname").value = document.getElementById("name_" + id).innerHTML;
    document.getElementById("idedit").value = id;
}
function Del(id) {
    if (confirm("Xoá từ đã chọn")) {
        $.ajax({
            url: "/WordSynonym/Del",
            data: { id: id },
            dataType: "text",
            type: "POST",
            success: function (response) {
                if (response == "True") {
                    location.reload();
                }
                else {
                    alert("Xoá KHÔNG thành công");
                }
            }
        });
    }
}