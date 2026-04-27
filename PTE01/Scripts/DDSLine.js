function ChangeTarget(IDMe, IDLine) {
   let target = document.getElementById("target_" + IDMe + "+" + IDLine).value;
   let actual = document.getElementById("actual_" + IDMe + "+" + IDLine).value;
   let date = document.getElementById("date").value;
   $.ajax({
      url: "/DDSLines/ChangeTarget",
      data: { IDMe: IDMe, IDLine: IDLine, target: target, actual: actual, date: date },
      dataType: "text",
      type: "POST",
      success: function (response) {
      }
   });
}
function CreateProblem(IDMea, IDLine) {
   let date = document.getElementById("date").value;
   $.ajax({
      url: "/DDSLines/CreateProblem",
      data: { IDMe: IDMea, IDLine: IDLine, date: date },
      dataType: "text",
      type: "POST",
      success: function (response) {
         var temp = JSON.parse(response);
         var listuser = temp.modelUser;
         if (temp.TypePer != 0) {
            addProblem(IDMea, temp.IDProblem, listuser);
            ChangeTarget(IDMea, IDLine);
         }
      }
   });
}
function EditProblem(idPro) {
   let prob = document.getElementById("namePro_" + idPro).value;
   let att = document.getElementById("filePro_" + idPro).value;
   $.ajax({
      url: "/DDSDepartment/EditDetail",
      data: { IDDetail: idPro, prob: prob, att: att },
      dataType: "text",
      type: "POST",
      success: function (response) {
      }
   });
}
function addProblem(idMea, idPro, listUser) {
   var problem = '<div class="row">'
   problem += '<div class="col-5" id = "problem_' + idPro + '">'
   problem += '<div class="input-group " >'
   problem += '<input type="text" class="form-control" id="namePro_' + idPro + '" onfocusout="EditProblem(' + idPro + ')"/>'
   problem += '<div class="input-group-append">'
   problem += '<span class="input-group-text"><i class="fa fa-file" style="color: #007bff" id="btnSelectFile_' + idPro + '"></i></span>'
   problem += '<input style="display:none" id="filePro_' + idPro + '" onchange="EditProblem(' + idPro + ')"/>'
   problem += '</div>'
   problem += ' <div class="input-group-append">'
   problem += ' <span class="input-group-text"><i class="fa fa-plus" style="color:red" onclick="CreateNewAction(' + idPro + ')"></i></span>'
   problem += ' </div>'
   problem += '</div >'
   problem += '</div >'
   problem += ' <div class="col-7" id="action_' + idPro + '">'
   problem += '<div class="row" style="padding-top:0px">'
   problem += '<div class="col-6">'
   problem += '<input type="text" class="form-control" id="nameTask_' + idPro + '_1" />'
   problem += '</div>'
   problem += ' <div class="col-3">'
   problem += ' <select class="form-control select2" style="width:100%" id="ownerTask_' + idPro + '_1">'
   problem += ' <option value="">Chọn</option>'
   problem += ' </select>'
   problem += '</div>'
   problem += ' <div class="col-3">'
   problem += ' <div class="input-group">'
   problem += '<input class="form-control" readonly id="dateTask_' + idPro + '_1"/>'
   problem += ' <div class="input-group-append">'
   problem += ' <span class="input-group-text" id="CreateTask_' + idPro + '_1"><i class="fa fa-save" style="color: #007bff" onclick="CreateTask(' + idPro + ',1)"></i></span>'
   problem += ' </div>'
   problem += '</div>'
   problem += ' </div>'
   problem += '</div>'
   problem += '</div>'
   problem += '</div>'
   problem += ' </div>'
   problem += '</div >'
   $("#problem_" + idMea).append(problem);
   $("#dateTask_" + idPro + "_1").datepicker()
   var ListUser = JSON.parse(listUser);
   $.each(ListUser, function (index, value) {
      $("#ownerTask_" + idPro + "_1").append($("<option></option>").val(this.ID).html(this.ID + ":" + this.Name));
   });
   $('.select2').select2();
   $("#btnSelectFile_" + idPro).on('click', function (e) {
      e.preventDefault();
      var finder = new CKFinder();
      finder.selectActionFunction = function (url) {
         $("#filePro_" + idPro).val(url);
         $("#btnSelectFile_" + idPro).attr("style", "font-size: 24px;color:#f00");
         EditProblem(idPro);
      };
      finder.popup();
   })
}
function CreateTask(IDDetail, index) {
   let prob = document.getElementById("namePro_" + IDDetail).value;
   let act = document.getElementById("nameTask_" + IDDetail + "_" + index).value;
   let owner = document.getElementById("ownerTask_" + IDDetail + "_" + index).value;
   let date = document.getElementById("dateTask_" + IDDetail + "_" + index).value;
   const line = document.getElementById("taskLine").value;
   if (prob == "" || act == "" || owner == "" || date == "") {
      alert("Chưa nhập đủ thông tin");
   }
   else {
      $.ajax({
         url: "/DDSLines/CreateTask",
         data: { IDDetail: IDDetail, owner: owner, date: date, act: act, line: line },
         dataType: "text",
         type: "POST",
         success: function (response) {
            if (response != 0) {
               $("#CreateTask_" + IDDetail + "_" + index).find("i").remove();
               var body = "<a title='CreateTask' href='/Task/Edit/" + response + "' ><i class='fa fa-tasks' style=' color: #03a9f4'></i></a>"
               $("#CreateTask_" + IDDetail + "_" + index).append(body);
               document.getElementById("namePro_" + IDDetail).setAttribute("disabled", "disabled");
               document.getElementById("filePro_" + IDDetail).setAttribute("disabled", "disabled");
               document.getElementById("nameTask_" + IDDetail + "_" + index).setAttribute("disabled", "disabled");
               document.getElementById("ownerTask_" + IDDetail + "_" + index).setAttribute("disabled", "disabled");
               document.getElementById("dateTask_" + IDDetail + "_" + index).setAttribute("disabled", "disabled");
            }
         }
      });
   }
}
function CreateNewAction(idPro) {
   var count = document.querySelectorAll('#action_' + idPro + ' .row').length + 1;
   var problem = '<div class="row" style="padding-top:0px">'
   problem += '<div class="col-6">'
   problem += '<input type="text" class="form-control" id="nameTask_' + idPro + '_' + count + '" />'
   problem += '</div>'
   problem += ' <div class="col-3">'
   problem += ' <select class="form-control select2" style="width:100%" id="ownerTask_' + idPro + '_' + count + '">'
   problem += ' <option value="">Chọn</option>'
   problem += ' </select>'
   problem += '</div>'
   problem += ' <div class="col-3">'
   problem += ' <div class="input-group">'
   problem += '<input class="form-control" readonly id="dateTask_' + idPro + '_' + count + '"/>'
   problem += ' <div class="input-group-append">'
   problem += ' <span class="input-group-text" id="CreateTask_' + idPro + '_' + count + '"><i class="fa fa-save" style="color: #007bff" onclick="CreateTask(' + idPro + ',' + count + ')"></i></span>'
   problem += ' </div>'
   problem += '</div>'
   $("#action_" + idPro).append(problem);
   $("#dateTask_" + idPro + "_" + count).datepicker()
   $.ajax({
      url: "/DDSDepartment/GetListUser",
      data: {},
      dataType: "text",
      type: "POST",
      success: function (response) {
         var temp = JSON.parse(response);
         var ListUser = JSON.parse(temp.status);
         $.each(ListUser, function (index, value) {
            $("#ownerTask_" + idPro + "_" + count).append($("<option></option>").val(this.ID).html(this.ID + ":" + this.Name));
         });
      }
   });
   $('.select2').select2();
}
function Next24(idTask, idMea) {
   $.ajax({
      url: "/DDSLines/Next24",
      data: { IDTask: idTask },
      dataType: "text",
      type: "POST",
      success: function (response) {
         if (response != 0) {
            const name = document.getElementById("name24_" + idTask).innerHTML;
            const owner = document.getElementById("owner24_" + idTask).innerHTML;
            const status = document.getElementById("status24_" + idTask).innerHTML;
            document.getElementById("task24_" + idTask).remove();
            let body = '<div class="col-12 row onetask">';
            body += '<div class="col-9 border-right-title text-left" id="nameNext_' + idTask + '">[DDSLine] ' + name + '</div>';
            body += ' <div class="col-2 border-right-title" id="ownerNext_' + idTask + '">' + owner + '</div>';
            body += '<div class="col-1 border-right-title" id="statusNext_' + idTask + '">' + status + '</div>';
            body += '</div >';
            $("#ListTaskMeaNext_" + idMea).append(body);
         }
         else {
            alert("Checked1")
         }
      }
   })
}
function NextAllFollow(idTask) {
   $.ajax({
      url: "/DDSLines/NextAllFollow",
      data: { IDTask: idTask },
      dataType: "text",
      type: "POST",
      success: function (response) {
         if (response != 0) {
            document.getElementById("task24_" + idTask).remove();
         }
         else {
            alert("Un")
         }
      }
   })
}
Date.prototype.addDays = function (days) {
   var date = new Date(this.valueOf());
   date.setDate(date.getDate() + days);
   return date;
}
function FormatDate(date) {
   return ((date.getMonth() > 8) ? (date.getMonth() + 1) : ('0' + (date.getMonth() + 1))) + '/' + ((date.getDate() > 9) ? date.getDate() : ('0' + date.getDate())) + '/' + date.getFullYear();
}

function setIDMea(id, type) {
   document.getElementById("taskIDMea").value = id;
   document.getElementById("taskType").value = type;
   var date = new Date();
   if (type == '24') {
      document.getElementById("taskEnd").value = FormatDate(date);
   } else {
      date1 = date.addDays(1);
      document.getElementById("taskEnd").value = FormatDate(date1);
   }
}
function GetFile() {
   $("#taskFile").on('click', function (e) {
      e.preventDefault();
      var finder = new CKFinder();
      finder.selectActionFunction = function (url) {
         $("#taskFile").val(url);
      };
      finder.popup();
   })
}
function CheckAddTask() {
   const name = document.getElementById("taskName").value;
   const id = document.getElementById("taskIDMea").value;
   const type = document.getElementById("taskType").value;
   const owner = document.getElementById("taskOwner").value;
   const start = document.getElementById("taskStart").value;
   const end = document.getElementById("taskEnd").value;
   const file = document.getElementById("taskFile").value;
   const note = document.getElementById("taskNote").value;
   const line = document.getElementById("taskLine").value;
   if (!name) {
      alert("Chưa điền tên công việc");
   }
   else if (!owner) {
      alert("Chưa chọn nhân viên");
   }
   else if (!end) {
      alert("Chưa chọn deadline");
   }
   else {
      $.ajax({
         url: "/DDSLines/AddTask24",
         data: { id: id, type: type, name: name, owner: owner, start: start, end: end, file: file, note: note, line: line },
         dataType: "text",
         type: "POST",
         success: function (response) {
            if (response != 0) {
               let body = '';
               if (type == '24') {
                  body = '<div class="col-12 row onetask">';
                  body += '<div class="col-7 border-right-title text-left" id="name24_' + response + '">[DDSLine] ' + name + '</div>';
                  body += ' <div class="col-2 border-right-title" id="owner24_' + response + '">' + owner + '</div>';
                  body += '<div class="col-1 border-right-title" id="status24_' + response + '"><i class="fa fa-clock-o fa-2x"></i></div>';
                  body += '<div class="col-1 border-right-title"><button class="btn btn-primary" type="button" onclick="Next24(' + response + ', ' + id + ')"><i class="fa fa-forward"></i></button></div>';
                  body += '<div class="col-1 "><button class="btn btn-secondary" type="button" onclick="NextAllFollow(' + response + ')"><i class="fa fa-list-ul"></i></button></div>';
                  body += '</div >';
               } else {
                  body = '<div class="col-12 row onetask">';
                  body += '<div class="col-9 border-right-title text-left" id="nameNext_' + response + '">[DDSLine] ' + name + '</div>';
                  body += ' <div class="col-2 border-right-title" id="ownerNext_' + response + '">' + owner + '</div>';
                  body += '<div class="col-1 border-right-title" id="statusNext_' + response + '"><i class="fa fa-clock-o fa-2x"></i></div>';
                  body += '</div >';
               }
               $("#ListTaskMea" + type + "_" + id).append(body);
               document.getElementById("cboxCloseItem").click();
               document.getElementById("taskName").value = "";
               document.getElementById("taskFile").value = "";
               document.getElementById("taskNote").value = "";
            }

            else {

            }
         }
      });
   }
}