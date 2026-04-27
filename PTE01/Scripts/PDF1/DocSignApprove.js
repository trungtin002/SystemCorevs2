var complete = 0;
var numPages = 0;
$(document).ready(function () {
    while (true) {
        if (complete == numPages && numPages != 0) {
            LoadSign();
            break;
        }
    }
});
function AP(type) {
    let pw = prompt("Password:", "");
    if (type == 0) {
        Approve(pw);
    }
    else {
        ApproveAll(pw);
    }
}
function ApproveAll(pw) {
    Save();
    const list = document.getElementById('parametriContainer').children;
    $.each(list, function (index, value) {
        var idPos = document.getElementById(value.id).getAttribute("data-sign");
        var id = value.id.split("_")[1];
        $.ajax({
            url: "/DocumentSign/Approve",
            data: { id: id, pw: pw, idPos: idPos },
            dataType: "json",
            type: "POST",
            success: function (response) {
                if (response.status == -1) {

                }
                else if (response.status == "0") {
                    document.getElementById("I" + value.id).src = "data:image/png;base64," + response.img;
                }
                else if (response.status == "1") {
                    alert("Sai Mật khẩu");
                    document.getElementById("I" + value.id).src = "/Assets/img/Sign/sign2.png";
                }
                else {
                    alert("Không đúng vị trí");
                    document.getElementById("I" + value.id).src = "/Assets/img/Sign/sign2.png";
                }
            }
        });
    });
}
function Approve(pw) {
    Save();
    var Strid = document.getElementById("IDTarget").value;
    if (Strid.charAt(0) != "I") {
        Strid = "I" + Strid;
    }
    var idPos = document.getElementById(Strid.substring(1)).getAttribute("data-sign");
    console.log(idPos);
    var id = Strid.split("_")[1];
    $.ajax({
        url: "/DocumentSign/Approve",
        data: { id: id, pw: pw, idPos: idPos },
        dataType: "json",
        type: "POST",
        success: function (response) {
            if (response.status == -1) {

            }
            else if (response.status == "0") {
                document.getElementById(Strid).src = "data:image/png;base64," + response.img;
            }
            else if (response.status == "1") {
                alert("Sai Mật khẩu");
                document.getElementById(Strid).src = "/Assets/img/Sign/sign2.png";
            }
            else {
                alert("Không đúng vị trí");
                document.getElementById(Strid).src = "/Assets/img/Sign/sign2.png";
            }
        }
    });
}
function ReSize(type) {
    var resize = $("#selectorContainer").width() / 20;
    var ID = document.getElementById("IDTarget").value;
    if (ID == "") {
        alert("Chưa chọn");
    }
    else {
        var width = document.getElementById(ID).offsetWidth;
        if (type == 0) {
            width -= resize;
        }
        else {
            width += resize;
        }
        document.getElementById(ID).width = width;
    }
}
function Target() {
    document.getElementById("property").style.display = "";
    var IDEmpSign = "";
    $("#slSign").select2({ disabled: 'readonly' });
    document.getElementById("toolsign").style.display = "";

    if (event.target.id.charAt(0) == "I") {
        document.getElementById("IDTarget").value = event.target.id;
        IDEmpSign = document.getElementById(event.target.id.substring(1)).getAttribute('data-sign');
    }
    else {
        document.getElementById("IDTarget").value = "I" + event.target.id;
        IDEmpSign = document.getElementById(event.target.id).getAttribute('data-sign');
    }
    $('#slSign').val(IDEmpSign);
    $('#slSign').trigger('change');
}
function LoadSign() {
    var id = document.getElementById("IDPDF").value;
    $.ajax({
        url: "/DocumentSign/GetApprove",
        data: { idPdf: id },
        dataType: "json",
        type: "POST",
        success: function (response) {
            $.each(response.list, function (index, value) {
                var Postop = value.PosTop * $("#selectorContainer").height();
                var Posleft = value.PostLeft * $("#selectorContainer").width();
                var width = $("#selectorContainer").width() * value.RatioW;
                /**/
                if (value.Approve == true) {
                    var body = '<div onclick="Target()" id="signold_' + value.ID + '" class="drag-drop dropped-out oldSign" data-status="1" data-sign ="' + value.IDEmp + '" data-x="' + Posleft + '" data-y="' + Postop + '" style="background-color:transparent; border:unset;transform: translate(' + Posleft + 'px, ' + Postop + 'px);"> <img width="' + width + 'px" id="Isignold_' + value.ID + '" src="data:image/png;base64,' + value.img + '" style="object-fit: fill" /></div>';
                }
                else {
                    var body = '<div onclick="Target()" id="signold_' + value.ID + '" class="drag-drop dropped-out oldSign" data-status="0" data-sign ="' + value.IDEmp + '" data-x="' + Posleft + '" data-y="' + Postop + '" style="background-color:transparent; border:unset;transform: translate(' + Posleft + 'px, ' + Postop + 'px);"> <img width="' + width + 'px" id="Isignold_' + value.ID + '" src="/DocSign/requestsign.png" style="object-fit: fill" /></div>';
                }/**/
                $("#parametriContainer").append(body);
            });
        }
    });
};
function dragMoveListener(event) {
    var target = event.target,
        // keep the dragged position in the data-x/data-y attributes
        x = (parseFloat(target.getAttribute('data-x')) || 0) + event.dx,
        y = (parseFloat(target.getAttribute('data-y')) || 0) + event.dy;

    // translate the element
    target.style.webkitTransform =
        target.style.transform = 'translate(' + x + 'px, ' + y + 'px)';

    // update the posiion attributes
    target.setAttribute('data-x', x);
    target.setAttribute('data-y', y);
}
function Save() {
    var name = document.getElementById("NamePDF").value;
    var id = document.getElementById("IDPDF").value;

    $.ajax({
        url: "/DocumentSign/EditPDF",
        data: { id: id, name: name },
        dataType: "text",
        type: "POST",
        success: function (response) {
        }
    });
    const list = document.getElementById('parametriContainer').children;
    $.each(list, function (index, value) {
        var stringid = value.id;
        var IDEmpSign = document.getElementById(stringid).getAttribute('data-sign');
        if (IDEmpSign == "null" || IDEmpSign == "") {
            IDEmpSign = document.getElementById("slSign").value
        }
        if (IDEmpSign == "null" || IDEmpSign == "") {
            document.getElementById("I" + stringid).src = "/Assets/img/Sign/sign1.png";
        }
        else {
            if (stringid.includes("signold")) {
                var PostSignTopR = document.getElementById(stringid).getAttribute('data-y');
                var PostSignLeftR = document.getElementById(stringid).getAttribute('data-x');
                var perPosSignTop = PostSignTopR / $("#selectorContainer").height();
                var perPosSignLeft = PostSignLeftR / $("#selectorContainer").width();
                var perSignW = $("#I" + stringid).width() / $("#selectorContainer").width();
                $.ajax({
                    url: "/DocumentSign/EditSign",
                    data: { id: Number(stringid.split("_")[1]), idPDF: id, IDEmp: IDEmpSign, IDSign: 0, top: perPosSignTop, left: perPosSignLeft, ratio: perSignW, Status: true },
                    dataType: "text",
                    type: "POST",
                    success: function (response) {
                    }
                });
            }
            else {
                var PostSignTopR = document.getElementById(stringid).getAttribute('data-y')
                var PostSignLeftR = document.getElementById(stringid).getAttribute('data-x')
                var perPosSignTop = PostSignTopR / $("#selectorContainer").height();
                var perPosSignLeft = PostSignLeftR / $("#selectorContainer").width();
                var perSignW = $("#I" + stringid).width() / $("#selectorContainer").width();
                $.ajax({
                    url: "/DocumentSign/EditSign",
                    data: { id: 0, idPDF: id, IDEmp: IDEmpSign, IDSign: 0, top: perPosSignTop, left: perPosSignLeft, ratio: perSignW, Status: true },
                    dataType: "text",
                    type: "POST",
                    success: function (response) {
                        document.getElementById(stringid).id = "signold_" + response;
                    }
                });
            }
        }
    });
}
