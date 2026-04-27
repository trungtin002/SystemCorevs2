$body = $("body");
$(document).on({
    ajaxStart: function () { $body.addClass("loading"); },
    ajaxStop: function () { $body.removeClass("loading"); }
});

function FinalText(type) {
    document.getElementById("divCountTime").style.display = "none";
    if (type == 1) {
        // Điều chỉnh nội dung cho trường hợp thành công
        document.getElementById("imgthatbai").style.display = "none";
        document.getElementById("title").innerText = "CONGRATULATIONS";
        document.getElementById("desc").innerText = "You have passed the test";
        document.getElementById("score").innerText = "You score: " + score;
    }
    else {
        //điều chỉnh nội dung cho trường hợp thất bại
        document.getElementById("imgcongr").style.display = "none";
        document.getElementById("title").innerText = "FAILURE";
        document.getElementById("desc").innerText = "Thank you for participating in the test";
        document.getElementById("score").innerText = "You score: " + score;
        document.getElementById("birthday").style.display = "none";
        document.getElementById("congratsContainer").style.backgroundColor = "#6c757d";
        document.getElementById("congratsContainer").style.transform = "none";
        document.getElementById("congratsContainer").style.top = "unset";
        document.getElementById("congratsContainer").style.left = "unset";
        document.getElementById("congratsContainer").style.position = "unset";
        document.getElementById("congratsContainer").style.margin = "auto";

    }
}
function processResponse(response, ListA, ListStringA) {
    ListA.forEach(function (item) {
        let id = item.id.split("_")[1];
        if (ListStringA.includes(id)) {
            item.classList.add(response.ListTrue.includes(Number(id)) ? "correctA" : "wrongA");
        } else {
            item.classList.add(response.ListTrue.includes(Number(id)) ? "correctA" : "notChooseA");
        }
    });
}
function goToNextQuestion(IDQ, NextID, countTime) {
    document.getElementById("ShowQ_" + IDQ).style.display = "none";
    document.getElementById("totalscore").innerHTML = score + " đ";
    if (NextID != 0) {
        document.getElementById("ShowQ_" + NextID).style.display = "";
        CountDown(countTime, countTime, NextID);
    }
    else {
        let Benchmark = document.getElementById("Benchmark").value;
        if ((score / Benchmark) >= 1) {
            FinalText(1);
        }
        else {
            FinalText(0);
        }
        document.getElementById("body").style.display = "none";
        document.getElementById("showCong").style.display = "";
    }
}
function Next(IDQ, NextID) {
    const countTime = document.getElementById("TimeCount").value;
    const TimeLeft = countTime - document.getElementById("CountTime").innerHTML.split("/")[0];
    const IDExam = document.getElementById("IDExam").value;
    let ListAChoose = document.getElementById("ListAns_" + IDQ).querySelectorAll(".chooseA");
    let ListStringA = "";
    let CheckTime = TimeID;
    for (let i = 0; i < ListAChoose.length; i++) {
        ListStringA += ListAChoose[i].id.split("_")[1] + "&";
    }
    let data = {
        IDE: IDExam, IDQ: IDQ, IDTime: CheckTime, Time: TimeLeft, ListStrA: ListStringA
    };
    if (ListStringA.length > 0) {
        clearTimeout(IDCountDown);
        $.ajax({
            url: "/Exam/ActionOne",
            data: data,
            dataType: "json",
            type: "POST",
            success: function (response) {
                let ListA = document.getElementById("ListAns_" + IDQ).querySelectorAll("div");
                processResponse(response, ListA, ListStringA);
                score += response.Point;
                setTimeout(function () {
                    goToNextQuestion(IDQ, NextID, countTime);

                }, 2000);
            }
        });
    }
    else {
        goToNextQuestion(IDQ, NextID, countTime);
        showNew("fa-remove", "#dc3545", "Lỗi", "Chưa chọn câu trả lời");
    }
}
function ChooseAns(id) {
    let element = document.getElementById("Answer_" + id);
    if (element.className.includes("chooseA")) {
        document.getElementById("Answer_" + id).classList.remove("chooseA");
        document.getElementById("checkbox_" + id).checked = false;
    }
    else {
        document.getElementById("Answer_" + id).classList.add("chooseA");
        document.getElementById("checkbox_" + id).checked = true;
    }
}
function CountDown(timeout, counttime, IDQ) {
    timeout--;
    if (timeout < 0) {
        clearTimeout(IDCountDown);
        showNew("fa-floppy-o", "#007bff", "Hết giờ", "Hết giờ");
        setTimeout(function () {
            document.getElementById("btnNext_" + IDQ).click();
        }, 1000);

    }
    else {
        document.getElementById("CountTime").innerHTML = timeout + "/" + counttime + "s";
        document.getElementById("Prog").style.width = (timeout / counttime) * 100 + "%";
        IDCountDown = setTimeout(CountDown, 1000, timeout, counttime, IDQ);
    }
}