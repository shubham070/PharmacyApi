const apiBase = '/api/medicines';

async function fetchMedicines(search) {
  const url = search ? `${apiBase}?search=${encodeURIComponent(search)}` : apiBase;
  const res = await fetch(url);
  return res.json();
}

function formatPrice(p) {
  return Number(p).toFixed(2);
}

function renderTable(items) {
  const tbody = document.querySelector('#medTable tbody');
  tbody.innerHTML = '';
  const now = new Date();
  items.forEach(it => {
    const tr = document.createElement('tr');
    const expiry = new Date(it.expiryDate || it.expiry);
    const days = Math.ceil((expiry - now) / (1000 * 60 * 60 * 24));
    if (days < 30) tr.classList.add('near-expiry');
    if (it.quantity < 10) tr.classList.add('low-stock');
    const nameTd = document.createElement('td'); nameTd.textContent = it.fullName; tr.appendChild(nameTd);
    const brandTd = document.createElement('td'); brandTd.textContent = it.brand || ''; tr.appendChild(brandTd);
    const expiryTd = document.createElement('td'); expiryTd.textContent = expiry.toLocaleDateString(); tr.appendChild(expiryTd);
    const qtyTd = document.createElement('td'); qtyTd.textContent = it.quantity; tr.appendChild(qtyTd);
    const priceTd = document.createElement('td'); priceTd.textContent = formatPrice(it.price); tr.appendChild(priceTd);
    tbody.appendChild(tr);
  });
}

async function load(search) {
  const items = await fetchMedicines(search);
  renderTable(items);
}

document.getElementById('refreshBtn').addEventListener('click', () => load());
document.getElementById('searchBtn').addEventListener('click', () => {
  const s = document.getElementById('search').value;
  load(s);
});

document.getElementById('addForm').addEventListener('submit', async (e) => {
  e.preventDefault();
  const f = e.target;
  const data = {
    fullName: f.fullName.value,
    brand: f.brand.value,
    expiryDate: f.expiry.value,
    quantity: Number(f.quantity.value),
    price: Number(f.price.value),
    notes: f.notes.value
  };
  const res = await fetch(apiBase, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) });
  if (res.ok) {
    f.reset();
    load();
  } else {
    alert('Failed to add medicine');
  }
});

// initial load
load();
