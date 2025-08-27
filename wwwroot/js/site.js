// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function ConfirmDelete() {
    var result = DevExpress.ui.dialog.custom({
        title: "Confirmation",
        messageHtml: "<div class=row><div class='col-12 text-center' style='font-size:50px;color:#ed4040;'><i class='fas fa-question-circle'></i></div><div class='col-12 text-center' style='font-size:14px;'>Are you sure you want to delete this data?<br> Please confirm your action</div></div>",
        buttons: [
            { text: "Yes", type: "danger", onClick: function () { return true } },
            { text: "No", type: "default", onClick: function () { return false } }
        ]
    });
    $(".dx-dialog .dx-popup-title").find("div:contains('Confirmation')").parent().css("background-color", "#3c8dbc");
    $(".dx-dialog .dx-popup-title").find("div:contains('Confirmation')").parent().css("color", "white");

    return result;
}
function Message(message, tipe) {
    if (tipe == 'e') {
        var result = DevExpress.ui.dialog.custom({
            title: "Error",
            messageHtml: "<div class=row><div class='col-12 text-center' style='font-size:50px;color:#ed4040;'><i class='fas fa-times-circle'></i></div><div class='col-12 text-center' style='font-size:14px;'>" + message + "</div></div>",
            buttons: [
                { text: "OK", type: "default", onClick: function () { return } }
            ]
        });
        $(".dx-dialog .dx-popup-title").find("div:contains('Confirmation')").parent().css("background-color", "#3c8dbc");
        $(".dx-dialog .dx-popup-title").find("div:contains('Confirmation')").parent().css("color", "white");

        return result;
    }
    else if (tipe == 'i') {
        var result = DevExpress.ui.dialog.custom({

            title: "Information",
            messageHtml: "<div class=row><div class='col-12 text-center' style='font-size:50px;color:#5475ed;'><i class='fas fa-info-circle'></i></div><div class='col-12 text-center' style='font-size:14px;'>" + message + "</div></div>",
            buttons: [
                { text: "OK", type: "default", onClick: function () { return } }
            ]
        });
        $(".dx-dialog .dx-popup-title").find("div:contains('Confirmation')").parent().css("background-color", "#3c8dbc");
        $(".dx-dialog .dx-popup-title").find("div:contains('Confirmation')").parent().css("color", "white");
        return result;
    }
}