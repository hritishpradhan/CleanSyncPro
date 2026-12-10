document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("documentUploadForm");
    const uploadStatus = document.getElementById("uploadStatus");

    form.addEventListener("submit", function (e) {
        e.preventDefault();

        const type = document.getElementById("documentType").value;
        const fileInput = document.getElementById("documentFile");
        const file = fileInput.files[0];

        if (!type || !file) {
            showStatus("Please select both document type and file.", "danger");
            return;
        }

        // Simulate upload (you can replace this with actual AJAX/file upload logic)
        setTimeout(() => {
            showStatus(`Successfully uploaded ${file.name} as ${type}.`, "success");
            form.reset();
        }, 1000);
    });

    function showStatus(message, status) {
        uploadStatus.textContent = message;
        uploadStatus.className = `alert alert-${status} mt-4`;
        uploadStatus.classList.remove("d-none");
    }
});
