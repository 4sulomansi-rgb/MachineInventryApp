// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
window.onload = loadMedicines;

async function loadMedicines() {
    const res = await fetch('/api/medicines');
    const data = await res.json();

    let rows = '';

    data.forEach(m => {
        let color = '';
        if (m.isExpiringSoon) color = 'style="background:red"';
        else if (m.isLowStock) color = 'style="background:yellow"';

        rows += `
        <tr ${color}>
            <td>${m.fullName}</td>
            <td>${m.expiryDate.substring(0,10)}</td>
            <td>${m.quantity}</td>
            <td>${m.price}</td>
            <td>${m.brand}</td>
            <td><button onclick="sellMedicine(${m.id})">Sell</button></td>
        </tr>`;
    });

    document.getElementById('medicineTable').innerHTML = rows;
}

async function addMedicine() {
    const medicine = {
        fullName: name.value,
        notes: notes.value,
        expiryDate: expiry.value,
        quantity: parseInt(quantity.value),
        price: parseFloat(price.value),
        brand: brand.value
    };

    await fetch('/api/medicines', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(medicine)
    });

    loadMedicines();
}

async function sellMedicine(id) {
    const qty = prompt("Enter quantity");
    if (!qty) return;

    await fetch(`/api/medicines/${id}/sell?quantity=${qty}`, {
        method: 'POST'
    });

    loadMedicines();
}