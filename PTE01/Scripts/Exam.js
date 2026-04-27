function Show(id) {
    document.getElementById(id).style.height = "200px";
}
function Hidden(id) {
    document.getElementById(id).style.height = "100px";
}

function UploadCKfinder(id) {
    var finder = new CKFinder();
    finder.selectActionFunction = function (url) {
        $('#I_' + id).val(url);
        $('#btnViewFile').attr("href", $('#I_' + id).val());
        UpdateImageQ(id);
    };
    finder.popup();
}
function Del(id) {
    $.ajax({
        url: "/ExamSet/DelQ",
        data: { IDQ: id },
        dataType: "json",
        type: "POST",
        success: function (response) {
            document.getElementById("Ques_" + id).remove();
            document.getElementById("hr_" + id).remove();
        }
    });
}

function DelA(Q,id) {
    $.ajax({
        url: "/ExamSet/DelA",
        data: { IDA: id },
        dataType: "json",
        type: "POST",
        success: function (response) {
            document.getElementById("Ans_" + Q+"_" + id).remove();
        }
    });
}
function UpdateNameQ(id) {
    const x = document.getElementById("Q_" + id);
    var value = x.value;
    $.ajax({
        url: "/ExamSet/UpdateNameQ",
        data: { id: id, value: value },
        dataType: "json",
        type: "POST",
        success: function () {
        
        }
    });
}
function UpdatePointQ(id) {
    const x = document.getElementById("P_" + id);
    var value = x.value;
    $.ajax({
        url: "/ExamSet/UpdatePointQ",
        data: { id: id, value: value },
        dataType: "json",
        type: "POST",
        success: function () {

        }
    });
}
function UpdateImageQ(id) {
    const x = document.getElementById("I_" + id);
    var value = x.value;
    $.ajax({
        url: "/ExamSet/UpdateImageQ",
        data: { id: id, value: value },
        dataType: "json",
        type: "POST",
        success: function () {

        }
    });
}
function UpdateNameA(id,idQ) {
    const x = document.getElementById("A_" + idQ+"_"+id);
    var value = x.value;
    $.ajax({
        url: "/ExamSet/UpdateNameA",
        data: { id: id, value: value },
        dataType: "json",
        type: "POST",
        success: function () {

        }
    });
}
function UpdateCorrectA(id, idQ) {
    const x = document.getElementById("C_" + idQ + "_" + id);
    var value = x.checked;
    $.ajax({
        url: "/ExamSet/UpdateCorrectA",
        data: { id: id, value: value },
        dataType: "json",
        type: "POST",
        success: function () {

        }
    });
}


function NewQuestion() {
    let IDSet = document.getElementById("ID").value;
    $.ajax({
        url: "/ExamSet/CreateQuestion",
        data: { IDSet: IDSet },
        dataType: "json",
        type: "POST",
        success: function (response) {
            let id = response;
            var body = '';
            body += '<div class="card" id="SQ_' + id + '" style="margin-top: 15px;">';
            body += '    <div class="card-header"> ';
            body += '        <h3 class="card-title" style="font-weight: bold; color: #E91E63;">CÂU HỎI</h3> ';
            body += '        <div class="card-tools">       ';
            body += '           <button type="button" class="btn" style="float: left; background: #03A9F4;" onclick="NewAnswer(' + id + ')">Thêm đáp án <i class="fa fa-plus-circle"></i></button>       ';
            body += '           <button type="button" class="btn" style="float: left; background: #f57d74;" onclick="Del(' + id + ')">Xóa câu hỏi <i class="fa fa-trash"></i></button>       ';
            body += '           <button type="button" class="btn saveQ" style="background: #4CAF50; display:none" onclick="Save(' + id + ')">Lưu thông tin <i class="fa fa-save"></i></button>       ';
            body += '        </div>       ';
            body += '    </div> ';
            body += '    <div class="card-body"> ';
            body += '        <div class="row" id="Ques_' + id + '"> ';
            body += '            <div class="col-8"> ';
            body += '                <div class="row"> ';
            body += '                    <label>Nội dung Câu hỏi</label> ';
            body += '                    <input class="form-control question" value="" type="text" id="Q_' + id + '" placeholder="Câu hỏi"  onchange="UpdateNameQ(' + id + ')"/> ';
            body += '                </div> ';
            body += '            </div> ';
            body += '            <div class="col-4"> ';
            body += '                <div class="row"> ';
            body += '                    <div class="col-4"> ';
            body += '                        <label>Điểm</label> ';
            body += '                        <input class="form-control" type="number" min="1" id="P_' + id + '" value="1" style="font-weight: bold; background: #8fd7f7"  onchange="UpdatePointQ(' + id + ')"/> ';
            body += '                        <input type="number" id="L_' + id + '" value="1" style="display:none" /> ';
            body += '                    </div> ';
            body += '                    <div class="col-8"> ';
            body += '                        <label>Hình ảnh </label> <br /> ';
            body += '                        <div class="input-group mb-3"> ';
            body += '                            <input type="text" id="I_' + id + '" class="form-control" value="" onchange="UpdateImageQ(' + id + ')" /> ';
            body += '                            <div class="input-group-prepend" onclick="UploadCKfinder(' + id + ')"> ';
            body += '                                <span class="input-group-text"><i class="fa fa-upload"></i></span> ';
            body += '                            </div> ';
            body += '                        </div> ';
            body += '                    </div> ';
            body += '                </div> ';
            body += '            </div> ';
            body += '           <div class="col-12 ">                                                                                                                      ';
            body += '                       <div class="row listanw_' + id + '">';
            body += '                                                                                                                                 ';
            body += '                     </div>                                                                                                            ';
            body += '           </div>                                                                                                                      ';
            body += '        </div> ';
            body += '    </div> ';
            body += '</div> ';
            body += ' ';
            body += ' ';
            body += ' ';

            $(".listquest").append(body);

        }
    });
}
function NewAnswer(question) {
    $.ajax({
        url: "/ExamSet/CreateAnswer",
        data: { IDQ: question },
        dataType: "json",
        type: "POST",
        success: function (response) {
            let id = response;
            var aws = '';
            aws += '  <div class="col-6 CountA_' + question + '"id="Ans_' + id + '"> ';
            aws += '      <div class="input-group"> ';
            aws += '          <input id="A_' + question + '_' + id + '" type="text" class="form-control answer"  placeholder="Đáp án" style="background: #b9f5bb;" onchange="UpdateNameA(' + id + ',' + question + ')" /> ';
            aws += '          <div class="input-group-prepend"> ';
            aws += '              <div class="input-group-text"> ';
            aws += '                   <input type="checkbox" id="C_' + question + '_' + id + '" style="width: 30px; height: 30px;"  onchange="UpdateCorrectA(' + id + ',' + question + ')">';
            aws += '              </div> ';
            aws += '              <div class="input-group-text"><i class="fa fa-trash" style="color: red; font-size: 30px;" onclick="DelA(' + id + ')"></i></div> ';
            aws += '          </div> ';
            aws += '      </div> ';
            aws += '  </div> ';

            $(".listanw_" + question).append(aws);
        }
    });
}