var times1 = 0;
var timeout1 = 9;
let IDCountDown1;
$(document).ready(function () {
    setInterval(() => {
        times1 += 1;
        if (times1 > 0) {
            document.getElementById("ShowAlert").click();
            CountDown();
        }
        else {
            checkSession();
        }
    }, 00000); // Time out Session
});
function checkSession() {
    $.ajax({
        url: "/Home/AutoRefesh",
        data: {},
        dataType: "text",
        type: "POST",
        success: function (response) {
            if (response != 1) {
                location.reload(); // nếu time out => reload page
            }
        }
    });
}

function CountDown() {
    timeout1 = timeout1 - 1;
    document.getElementById("TimeDown").innerHTML = timeout1;
    if (timeout1 <= 0) {
        LogOut();
    }
    IDCountDown1 = setTimeout(CountDown, 1000);
}
function Continue() {
    checkSession();
    clearTimeout(IDCountDown1);
    time1s = 0;
    timeout1 = 9;
}
function LogOut() {
    location.href = "/Login/Logout";
}