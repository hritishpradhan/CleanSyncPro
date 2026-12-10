// myAvailability.js

document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("availabilityForm");
    const daySelect = document.getElementById("daySelect");
    const fromTime = document.getElementById("fromTime");
    const toTime = document.getElementById("toTime");
    const timeSlotList = document.getElementById("timeSlotList");

    form.addEventListener("submit", function (e) {
        e.preventDefault();

        const day = daySelect.value;
        const from = fromTime.value;
        const to = toTime.value;

        if (day && from && to) {
            const li = document.createElement("li");
            li.textContent = `${day}: ${from} - ${to}`;
            timeSlotList.appendChild(li);

            form.reset();
        }
    });
});
