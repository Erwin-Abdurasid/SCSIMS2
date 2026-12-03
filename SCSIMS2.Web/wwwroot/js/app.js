// Focusing on a certain element with a certain ID
function focusElement(id) {
    let element =
        document.getElementById(id);

    if (element !== null)
        element.focus();
}

// Works like Browser's Back Button
function backPage() {
    history.back();
}