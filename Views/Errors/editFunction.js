// editFunction.js
$("#editWindow").kendoWindow({
    position: {
        top: 100 // Adjust the top position here (e.g., 100 pixels from the top)
    },
    height: 300, // Set the desired height of the window
    width: 600, // Set the desired width of the window
    modal: true,
    visible: false,
    actions: ["Close"]
});
function openEditWindow(uniqueID) {
    var url = '@Url.Action("Edit", "Errors")/' + uniqueID;
    $("#editWindow").data("kendoWindow").refresh({
        url: url,
        data: { uniqueID: uniqueID }
    }).center().open();
}
function onEditWindowClose(e) {
    // Check if the window is closed intentionally by the "Back to List" button
    if (e.userTriggered) {
        // Redirect to the index page
        window.location.href = '@Url.Action("Index", "Errors")';
    } else {
        // If the close event was triggered in any other way (e.g., clicking "X"), just destroy the window
        $("#editWindow").data("kendoWindow").destroy();
    }
}
function priorityLabel(priority) {
    switch (priority) {
        case 'H':
            return 'High';
        case 'M':
            return 'Medium';
        case 'L':
            return 'Low';
        default:
            return '';
    }
}
