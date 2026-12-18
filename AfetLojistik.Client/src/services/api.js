const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5048/api';

async function request(path, options = {}) {
  const response = await fetch(`${API_BASE}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(options.headers || {})
    },
    ...options
  });

  const text = await response.text();
  let data = null;
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = text;
    }
  }

  if (!response.ok) {
    const hataMesaji =
      (data && (data.hata || data.message || data.title)) ||
      `API hatası (${response.status})`;
    throw new Error(hataMesaji);
  }

  return data;
}

export const api = {
  getDashboard: () => request('/dashboard'),
  getStok: () => request('/stok'),
  createStok: (payload) =>
    request('/stok', {
      method: 'POST',
      body: JSON.stringify(payload)
    }),
  getStratejiOnizleme: (kategori, miktar, aciliyet = 'Yuksek') =>
    request(
      `/stok/strateji-onizle?kategori=${encodeURIComponent(kategori)}&miktar=${encodeURIComponent(miktar)}&aciliyet=${encodeURIComponent(aciliyet)}`
    ),
  getTalepler: () => request('/talepler'),
  createTalep: (payload) =>
    request('/talepler', {
      method: 'POST',
      body: JSON.stringify(payload)
    }),
  updateTalepDurum: (id, onayDurumu) =>
    request(`/talepler/${id}/durum`, {
      method: 'PUT',
      body: JSON.stringify({ onayDurumu })
    }),
  getSevkiyatlar: () => request('/sevkiyatlar'),
  createSevkiyat: (payload) =>
    request('/sevkiyatlar', {
      method: 'POST',
      body: JSON.stringify(payload)
    }),
  updateSevkiyatDurum: (id, hedefDurum) =>
    request(`/sevkiyatlar/${id}/durum`, {
      method: 'PUT',
      body: JSON.stringify({ hedefDurum })
    }),
  importHariciVeri: (payload) =>
    request('/veri-aktarim', {
      method: 'POST',
      body: JSON.stringify(payload)
    })
};
