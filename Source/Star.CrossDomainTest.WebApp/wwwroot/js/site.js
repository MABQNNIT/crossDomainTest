function resetActionPickerDropdown() {
    document.getElementById("drpAction").selectedIndex = 0;
}

window.downloadFileFromStream = async (fileName, contentStreamReference) => {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
}

function loadDateTimePickers() {
    $('.datetimepicker').datetimepicker({
        language: 'pt-BR'
    });
}

var _modal = null;

function showMessageBox() {
    if (_modal == null) {
        _modal = new bootstrap.Modal(document.getElementById('messageDialog'), {});
    }

    _modal.show();
}