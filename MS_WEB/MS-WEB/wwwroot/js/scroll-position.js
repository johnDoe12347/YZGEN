window.scrollToBookingRow = function (id) {
    var cells = document.querySelectorAll("td[data-label='Booking NO']");

    for (var cell of cells) {
        if (cell.textContent.trim() === id) {
            cell.scrollIntoView({ behavior: 'auto', block: 'center' });
            return;
        }
    }
};

window.scrollToContainerRow = function (id) {
    var cells = document.querySelectorAll("td[data-label='コンテナNO']");

    for (var cell of cells) {
        if (cell.textContent.trim() === id) {
            cell.scrollIntoView({ behavior: 'auto', block: 'center' });
            return;
        }
    }
};

window.scrollToContainer = function (id) {
    var cells = document.querySelectorAll("td[data-label='コンテナNO ']");

    for (var cell of cells) {
        if (cell.textContent.trim() === id) {
            cell.scrollIntoView({ behavior: 'auto', block: 'center' });
            return;
        }
    }
};

window.scrollToBlRow = function (id) {
    var cells = document.querySelectorAll("td[data-label='B/L NO']");

    for (var cell of cells) {
        if (cell.textContent.trim() === id) {
            cell.scrollIntoView({ behavior: 'auto', block: 'center' });
            return;
        }
    }
};

window.scrollToListNoRow = function (id) {
    var cells = document.querySelectorAll("td[data-label='List NO']");

    for (var cell of cells) {
        if (cell.textContent.trim() === id) {
            cell.scrollIntoView({ behavior: 'auto', block: 'center' });
            return;
        }
    }
};

window.scrollToRowByEta = function (id) {
    var cells = document.querySelectorAll("td[data-label='ETA']");

    for (var cell of cells) {
        if (cell.textContent.trim() === id.trim()) {
            var row = cell.closest("tr");
            var offsetRow = row.previousElementSibling?.previousElementSibling || row;
            offsetRow.scrollIntoView({ behavior: 'auto', block: 'start' });
            return;
        }
    }
};
