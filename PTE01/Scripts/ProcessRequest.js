var item = {
   init: function () {
      item.registerEvents();
   },
   registerEvents: function () {
      $('.btnFindItem').off('click').on('click', function (e) {
         e.preventDefault();
         var btn = $(this);
         var name = $('#NameItem').val();
         $.ajax({
            url: "/Item/FindName",
            data: { name: name },
            dataType: "json",
            type: "POST",
            success: function (response) {
               var lankanListArray = JSON.parse(response.status);
               $("#Item").find("option").remove();
               $("#select2-Item-container").html("Chọn Item");
               $("#select2-Item-container").val("");
               $("#Item").append($("<option></option>").val("0").html("Chọn Item"));
               $.each(lankanListArray, function (index, value) {
                  $("#Item").append($("<option></option>").val(this.ItemId).html(this.ItemId + ":" + this.ItemName));
               });
            }
         });
      });
   }
}
item.init();
function FindItem() {
   var name = $('#NameItemFind').val();
   let type = document.getElementById("TypeSelectItem").value;
   $.ajax({
      url: "/ProcessRequest/FindName",
      data: { name: name, type: type },
      dataType: "json",
      type: "POST",
      success: function (response) {
         var lankanListArray = JSON.parse(response.status);
         $("#SelectITem").find("option").remove();
         $("#select2-SelectITem-container").html("Chọn Item");
         $("#select2-SelectITem-container").val("");
         $("#SelectITem").append($("<option></option>").val("").html("Chọn Item"));
         $.each(lankanListArray, function (index, value) {
            $("#SelectITem").append($("<option></option>").val(this.ItemId).html(this.ItemId + ":" + this.ItemName));
         });

      }
   });
}
function SetTypeSelect(type) {
   document.getElementById("TypeSelectItem").value = type;
}
function SelectedItem(a) {
   let type = document.getElementById("TypeSelectItem").value;
   document.getElementById("Items" + type).value = a.options[a.selectedIndex].value;
   document.getElementById("ShowItems" + type).value = a.options[a.selectedIndex].text;
   document.getElementById("cboxCloseItem").click();
}

//function Cancel(id) {
//   $.ajax({
//      url: "/ProcessRequest/CheckCancel",
//      data: { id: id },
//      dataType: "text",
//      type: "POST",
//      success: function (response) {
//         if (response == 2) {
//            showNew("fa-remove", "#dc3545", "Lỗi", "Phiếu đã được duyệt, không thể HUỶ"); // Erro
//         }
//         else {
//            var text = "Xác nhận HUỶ?";
//            if (response == 1) {
//               text = "Phiếu đã có dữ liệu. " + text;
//            }
//            if (confirm(text) == true) {
//               $.ajax({
//                  url: "/ProcessRequest/Cancel",
//                  data: { id: id },
//                  dataType: "text",
//                  type: "POST",
//                  success: function (response) {
//                     if (response == "True") {
//                        showNew("fa-check", "#007bff", "Thành công", "Thành công"); // Success
//                        window.location = '/ProcessRequest';
//                     }
//                  }
//               });
//            }
//         }
//      }
//   });
//}
function BoxParameter(type) {
   var idRequest = document.getElementById("IDRequestAll").value;
   $.ajax({
      url: "/ProcessRequest/Parameter",
      data: { type: type, id: idRequest },
      dataType: "text",
      type: "POST",
      success: function (response) {
         $("#inforEmp").remove();
         let lankanListArray = JSON.parse(response);
         let body = "<div class='col-md-12' id='inforEmp'>";
         body += "<select class='form-control select2' onchange='chooseParameter(this)' id='SlParameter" + type + "'>";
         body += "<option value = '0'>Chọn thông số</option>"
         $.each(lankanListArray.ListItem, function (index, value) {
            let date = new Date(parseInt(this.Date.replace("/Date(", "").replace(")/", "")));
            body += "<option value=" + this.id + ">" + this.itemcode + ": " + this.name + "- Version: " + this.Version + "- Date: " + date.getDate() + "/" + (date.getMonth() + 1) + "/" + date.getFullYear() + "</option>";
         });
         body += "</select>";
         body += "</div>";
         $("#inforParameter").append(body);
      }
   });
}
function chooseParameter(a) {
   let idRequest = document.getElementById(a.id).value;
   let type = a.id.replace("SlParameter", "") + "01";
   let type1 = a.id.replace("SlParameter", "");
   $.ajax({
      url: "/ProcessRequest/GetParameter",
      data: { type: type1, id: idRequest },
      dataType: "json",
      type: "POST",
      success: function (response) {
         document.getElementById("Amount" + type).value = response.Item.Amount;
         document.getElementById("Parameter" + type).value = response.Item.Parameter;
         document.getElementById("Item" + type).value = response.Item.Items;
         document.getElementById("ShowItem" + type).value = response.Item.Items;
         document.getElementById("Cycle" + type).value = response.Item.Cycle;
         document.getElementById("Description" + type).value = response.Item.Description;
         document.getElementById("DSBOM" + type).value = response.Item.BOM;
         document.getElementById("DSSuccessCriteria" + type).value = response.Item.SuccessCriteria;
         document.getElementById("Note" + type).value = response.Item.Note;
         document.getElementById("DSChangeItem" + type).checked = response.Item.ChangeItem;
         document.getElementById("DSChangeMachine" + type).checked = response.Item.ChangeItem;
         document.getElementById("DSChangeMethod" + type).checked = response.Item.ChangeMethod;
         document.getElementById("DSChangeOrder" + type).checked = response.Item.ChangeOrder;
         document.getElementById("DSChangeOrderText" + type).value = response.Item.ChangeOrderText;
         $("#Machine" + type).val(response.Item.Machine);
         $("#Machine" + type).trigger('change');
         document.getElementById("cboxClosePara").click();
      }
   });
}
function makeRequest(url, dataR, Message, id) {
   $.ajax({
      url: url,
      data: dataR,
      dataType: "text",
      type: "POST",
      success: function (response) {
         if (response == "1") {
            showNew("fa-check", "#007bff", "Thành công", Message + " thành công"); // Success
         } else {
            showNew("fa-remove", "#dc3545", "Lỗi", Message + " thất bại"); // Error
            if (document.getElementById(id).checked) {
               document.getElementById(id).checked = false;
            }
            else {
               document.getElementById(id).checked = true;
            }
         }
      }
   });
}
function ModalBODApproveAmount() {
   document.getElementById("amountApprove").value = document.getElementById("AmountAll").value;
}
function ManagerApprove(id) {
   var idRequest = document.getElementById("IDRequestAll").value;
   var url = "/ProcessRequest/Manager" + id + "Approve";
   id = "Man" + id;
   let data = { id: idRequest };
   var successMessage = document.getElementById(id).checked ? "Duyệt" : "Huỷ";
   makeRequest(url, data, successMessage, id);
}
function PlanApprove(id) {
   var idRequest = document.getElementById("IDRequestAll").value;
   var url = "/ProcessRequest/Plan" + id + "Approve";
   id = "Plan" + id;
   let data = { id: idRequest };
   var successMessage = document.getElementById(id).checked ? "Duyệt" : "Huỷ";
   makeRequest(url, data, successMessage, id);
}
function QAApprove(id) {
   var idRequest = document.getElementById("IDRequestAll").value;
   var url = "/ProcessRequest/QA" + id + "Approve";
   id = "QA" + id;
   let data = { id: idRequest };
   var successMessage = document.getElementById(id).checked ? "Duyệt" : "Huỷ";
   makeRequest(url, data, successMessage, id);
}
function QAApprove1(id) {
   var idRequest = document.getElementById("IDRequestAll").value;
   var url = "/ProcessRequest/QA" + id + "Approve1";
   id = "QA" + id + "1";
   let data = { id: idRequest };
   var successMessage = document.getElementById(id).checked ? "Duyệt" : "Huỷ";
   makeRequest(url, data, successMessage, id);
}
function ItemChange() {
   let item1 = document.getElementById("Item");
   document.getElementById("ItemName").value = item1.options[item1.selectedIndex].text.split(":")[1];
   $.ajax({
      url: "/ProcessRequestForm/GetLinkImg",
      data: { ItemCode: item1.options[item1.selectedIndex].text.split(":")[0] },
      dataType: "text",
      type: "POST",
      success: function (response) {
         document.getElementById("ItemImg").src = response;
      }
   });
}
function CusChange() {
   let item1 = document.getElementById("CustomerID")
   document.getElementById("CustomerName").value = item1.options[item1.selectedIndex].text.split(":")[1];
}
function deputyChange() {
   let item1 = document.getElementById("deputyID")
   document.getElementById("deputy").value = item1.options[item1.selectedIndex].text.split(":")[0];
}
function CheckRadio(id) {
   if ($('input[name=' + id + ']:checked').length > 0) {
      var form = document.getElementById(id);
      form.submit();
   } else {
      event.preventDefault();
      alert("Chưa Duyệt phiếu");
   }
}
function CheckCreateForm() {
   let Item = document.getElementById("Item").value;
   let Amount = document.getElementById("Amount").value;
   let RequestDate = document.getElementById("RequestDate").value;
   let Name = document.getElementById("Name").value;
   let LastProcess = document.getElementById("LastProcess").value;
   let Note = document.getElementById("Note").value;
   let CustomerID = document.getElementById("CustomerID").value;
   let Mold = document.getElementById("Mold").checked;
   if (Item == null || Item == "0") {
      event.preventDefault();
      alert("Chưa chọn Item");
   }
   else if (Amount == null || Amount == "") {
      event.preventDefault();
      alert("Chưa nhập Số lượng");
   }
   else if (RequestDate == null || RequestDate == "") {
      event.preventDefault();
      alert("Chưa chọn Ngày yêu cầu");
   }
   else if (Name == null || Name == "") {
      event.preventDefault();
      alert("Chưa nhập Nội dung");
   }
   else if (Note == null || Note == "") {
      event.preventDefault();
      alert("Chưa nhập Mục đích");
   }
   else if (CustomerID == 0) {
      event.preventDefault();
      alert("Chưa chọn Khách hàng");
   }
   else if ((LastProcess == null || LastProcess == "") && !Mold) {
      event.preventDefault();
      alert("Chưa chọn Công đoạn cuối cùng");
   }
   else {
      var form = document.getElementById("createRequest");
      form.submit();
   }
}
function CheckCreateForm2() {
   let Item = document.getElementById("Item").value;
   let Amount = document.getElementById("Amount").value;
   let CustomerID = document.getElementById("CustomerID").value;
   let Name = document.getElementById("Name").value;
   let RequestDate = document.getElementById("RequestDate").value;
   let KH = document.getElementById("BoxKH").checked;
   let EP = document.getElementById("BoxEP").checked;
   let XI = document.getElementById("BoxXI").checked;
   let SN = document.getElementById("BoxSN").checked;
   let LR = document.getElementById("BoxLR").checked;

   if (Item == null || Item == "0") {
      event.preventDefault();
      alert("Chưa chọn Item");
   }
   else if (RequestDate == null || RequestDate == "") {
      event.preventDefault();
      alert("Chưa chọn ngày yêu cầu");
   }
   else if (CustomerID == 0) {
      event.preventDefault();
      alert("Chưa chọn Khách hàng");
   } else if (Name == null || Name == "") {
      event.preventDefault();
      alert("Chưa nhập Nội dung");
   } else if (Amount == null || Amount == "") {
      event.preventDefault();
      alert("Chưa nhập Số lượng");
   }
   else if (KH == false && EP == false && XI == false && SN == false && LR == false) {
      event.preventDefault();
      alert("Chưa chọn phương thức sản xuất");
   }
   else {
      const form = document.getElementById("CreateRequest");
      form.submit();
   }
}
function CheckApproveForm() {
   let KH = document.getElementById("BoxKH").checked;
   let EP = document.getElementById("BoxEP").checked;
   let XI = document.getElementById("BoxXI").checked;
   let SN = document.getElementById("BoxSN").checked;
   let LR = document.getElementById("BoxLR").checked;
   if (KH == false && EP == false && XI == false && SN == false && LR == false) {
      event.preventDefault();
      alert("Chưa chọn phương thức sản xuất");
   }
}
//Check Create & Edit
function CheckCreateTK(ID) {
   let CheckDate = document.getElementById("date" + ID).value;
   let Amount = document.getElementById("Amount" + ID).value;
   let Item = document.getElementById("Item" + ID).value;
   let Description = document.getElementById("Description" + ID).value;
   let Parameter = document.getElementById("Parameter" + ID).value;
   let CheckMachine = document.getElementById("Machine" + ID).value;
   let Participant = document.getElementById("Participant" + ID).value;
   let Time = document.getElementById("Time" + ID).value;
   if (!CheckDate) {
      alert("Chưa nhập ngày");
      event.preventDefault();
   }
   else if (!CheckMachine) {
      alert("Chưa chọn Máy ép/Line");
      event.preventDefault();
   }
   else if (!Item) {
      alert("Chưa nhập Item");
      event.preventDefault();
   }
   else if (!Parameter) {
      alert("Chưa nhập Thông số");
      event.preventDefault();
   }
   else if (Amount <= 0) {
      alert("Chưa nhập Số lượng");
      event.preventDefault();
   }
   else if (!Description) {
      alert("Chưa nhập Nội dung");
      event.preventDefault();
   }
   else if (Participant <= 0) {
      alert("Chưa nhập Số người");
      event.preventDefault();
   }
   else if (Time <= 0) {
      alert("Chưa nhập Thời gian");
      event.preventDefault();
   }
   else {
      document.getElementById("Form" + ID).submit();
   }
}
function CheckCreateTT(ID) {
   let CheckDate = document.getElementById("date" + ID).value;
   let CheckMachine = document.getElementById("Machine" + ID).value;
   let Amount = document.getElementById("Amount" + ID).value;
   let Items = document.getElementById("Items" + ID).value;
   let Description = document.getElementById("Description" + ID).value;
   let Parameter = document.getElementById("Parameter" + ID).value;
   let Cycle = document.getElementById("Cycle" + ID).value;
   let ActualPrduction = document.getElementById("ActualPrduction" + ID).value;
   let Participant = document.getElementById("Participant" + ID).value;
   let Time = document.getElementById("Time" + ID).value;
   let UsedAmount = document.getElementById("UsedAmount" + ID).value;
   if (!CheckDate) {
      alert("Chưa nhập ngày");
      event.preventDefault();
   }
   else if (!CheckMachine) {
      alert("Chưa chọn Máy ép/Line");
      event.preventDefault();
   }
   else if (Amount <= 0) {
      alert("Chưa nhập Số lượng");
      event.preventDefault();
   }
   else if (!Parameter) {
      alert("Chưa nhập Thông số");
      event.preventDefault();
   }
   else if (!Items) {
      alert("Chưa nhập NVL/Gá");
      event.preventDefault();
   }
   else if (UsedAmount <= 0) {
      alert("Chưa nhập số lượng tiêu hao thực tế");
      event.preventDefault();
   }
   else if (!Description) {
      alert("Chưa nhập Nội dung");
      event.preventDefault();
   }
   else if (!ActualPrduction) {
      alert("Chưa nhập Thực tế");
      event.preventDefault();
   }
   else if (Participant <= 0) {
      alert("Chưa nhập Số người tham gia");
      event.preventDefault();
   }
   else if (Time <= 0) {
      alert("Chưa nhập Thời gian");
      event.preventDefault();
   }

   else if (Cycle <= 0) {
      alert("Chưa nhập Chu kỳ");
      event.preventDefault();
   }
   else {
      document.getElementById("Form" + ID).submit();
   }
}
function CheckCreateQA(ID) {
   let CheckDate = document.getElementById("date" + ID).value;
   let Amount = document.getElementById("Amount" + ID).value;
   if (!CheckDate) {
      alert("Chưa nhập ngày");
      event.preventDefault();
   }
   else if (Amount <= 0) {
      alert("Chưa nhập Số lượng");
      event.preventDefault();
   }
   else if ($("#Size" + ID).find("input[type='radio']:checked").length == 0) {
      alert("Chưa nhập Kích thước");
      event.preventDefault();
   }
   else if ($("#Function" + ID).find("input[type='radio']:checked").length == 0) {
      alert("Chưa nhập Chức năng");
      event.preventDefault();
   }
   else if ($("#External" + ID).find("input[type='radio']:checked").length == 0) {
      alert("Chưa nhập Ngoại quan");
      event.preventDefault();
   }
   else {
      document.getElementById("Form" + ID).submit();
   }
}
function SXCheck(type) {
   const idRequest = document.getElementById("IDRequestAll").value;
   const url = "/ProcessRequest/SXCheck" + type;
   const id = "SXCheck" + type;
   let data = { id: idRequest };
   const successMessage = document.getElementById(id).checked ? "Duyệt" : "Huỷ";
   makeRequest(url, data, successMessage, id);
}
function SXConfirm(type) {
   const idRequest = document.getElementById("IDRequestAll").value;
   const url = "/ProcessRequest/SXConfirm" + type;
   const id = "SXConfirm" + type;
   let data = { id: idRequest };
   const successMessage = document.getElementById(id).checked ? "Duyệt" : "Huỷ";
   makeRequest(url, data, successMessage, id);
}
function MoldOrEB() {
   if (event.target.id == "BoxKH") {
      document.getElementById("BoxEP").checked = false;
   }
   else {
      document.getElementById("BoxKH").checked = false;
   }
}
function UploadCKfinder(id) {
   event.preventDefault();
   var finder = new CKFinder();
   finder.selectActionFunction = function (url) {
      $('#' + id).val(url);
      $('#btnViewFile').attr("href", $('#' + id).val());
   };
   finder.popup();
}
function Permission(role) {
   var idrequest = document.getElementById('IDRequestAll').value;
   $.ajax({
      url: "/ProcessRequest/Permission",
      data: { IDRequest: idrequest, role: role },
      dataType: "text",
      type: "POST",
      success: function (response) {
         $("#inforEmp").remove();
         var body = "<div class='col-md-12' id='inforEmp'>";
         var lankanListArray = JSON.parse(response);
         console.log(lankanListArray)
         if (lankanListArray.status == 1) {
            body += "<select class='form-control select2' id='peremp'>";
            $.each(lankanListArray.ListUser, function (index, value) {
               if (lankanListArray.user == this.ID) {
                  body += "<option value=" + this.ID + " selected>" + this.ID + ": " + this.Name + "</option>";
               }
               else {
                  body += "<option value=" + this.ID + ">" + this.ID + ": " + this.Name + "</option>";
               }
            });
            body += "</select>";
            body += "<input type='hidden' class='form-control' id='peridrequest' value ='" + idrequest + "'/>";
            body += "<input type='hidden' class='form-control' id='perrole' value ='" + role + "'/>";
         }
         else {
            body += "<input type='text' class='form-control' id='peremp' value ='" + lankanListArray.ListUser.ID + ": " + lankanListArray.ListUser.Name + "' readonly/>";
            body += "<input type='hidden' class='form-control' id='peridrequest' value ='" + idrequest + "'/>";
            body += "<input type='hidden' class='form-control' id='perrole' value ='" + role + "'/>";
         }
         body += "</div>"
         $("#inforall").append(body);
      }
   });
}
function ChangePermission() {
   var peremp = document.getElementById('peremp').value;
   var peridrequest = document.getElementById('peridrequest').value;
   var perrole = document.getElementById('perrole').value;
   $.ajax({
      url: "/ProcessRequest/ChangePer",
      data: { idrequest: peridrequest, role: perrole, username: peremp },
      dataType: "text",
      type: "POST",
      success: function (response) {
         if (response == "True") {
            showNew("fa-check", "#007bff", "Thành công", "Cập nhật thành công"); // Success
         }
         else {
            showNew("fa-remove", "#dc3545", "Lỗi", "Cập nhật không thành công"); // Erro
         }
         document.getElementById("cboxClose").click();
      }
   });
}
function CheckApprove(id) {
   const check = document.getElementById("note" + id).value;
   if (check == null || check == "") {
      alert("Chưa nhập nội dung phê duyệt");
      event.preventDefault();
   }
   else {
      document.getElementById(id).submit();
   }
}
function SubmitRequest() {
   let selectedIds = "";
   let sum = 0;
   var checkboxes = document.querySelectorAll('input[name="ids"]:checked');
   checkboxes.forEach(function (checkbox) {
      selectedIds += checkbox.value + ",";
      sum += Number(document.getElementById("AmountRequest_" + checkbox.value).innerHTML);
   });
   document.getElementById("Amount").value = sum;
   document.getElementById("listIDRequest").value = selectedIds;
}