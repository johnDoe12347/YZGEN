window.clearInputData = function (inputId) {
    const input = document.getElementById(inputId);
    if (input) {
        input.value = '';
    }
};
