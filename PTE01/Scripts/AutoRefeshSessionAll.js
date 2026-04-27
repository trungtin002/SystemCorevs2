
$(document).ready(function () {
    setInterval(() => {       
        checkSession();
    }, 180000); // Time out Session
});
function checkSession() {
    $.ajax({
        url: "/Base/ClientCheckSession",
        data: {},
        dataType: "text",
        type: "POST",
        success: function (response) {
            if (response != 1) {
                alert("Mất kết nối Internet");
            }
            response = 0;
        }
    });
}

