// pricing.js

document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("pricingForm");
    const displayList = document.getElementById("pricingList");

    form.addEventListener("submit", function (e) {
        e.preventDefault();

        const hours = document.getElementById("workingHours").value;
        const rate = document.getElementById("ratePerHour").value;

        if (!hours || !rate) {
            alert("Please enter both working hours and rate.");
            return;
        }

        const total = hours * rate;

        const item = document.createElement("li");
        item.textContent = `Hours: ${hours}, Rate: ₹${rate}/hr, Total: ₹${total}`;
        displayList.appendChild(item);

        form.reset();
    });
});
