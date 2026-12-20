const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5048/api';

let authToken = null;
let yetkisizlikDinleyicisi = null;

export function tokenAyarla(token) {
  authToken = token || null;
}

export function yetkisizlikDinleyicisiAyarla(fn) {
  yetkisizlikDinleyicisi = typeof fn === 'function' ? fn : null;
}

async function request(path, options = {}) {
  const { headers: ozelBasliklar, ...digerSecenekler } = options;
  const headers = {
    'Content-Type': 'application/json',
    ...(authToken ? { Authorization: `Bearer ${authToken}` } : {}),
    ...(ozelBasliklar || {})
  };

  const response = await fetch(`${API_BASE}${path}`, {
    ...digerSecenekler,
    headers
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
    if (response.status === 401 && path !== '/auth/giris' && yetkisizlikDinleyicisi) {
      yetkisizlikDinleyicisi();
    }

    const varsayilanMesaj =
      response.status === 403
        ? 'Bu işlem için yetkiniz yok.'
        : `API hatası (${response.status})`;

    const hataMesaji =
      (data && (data.hata || data.message || data.title)) || varsayilanMesaj;
    throw new Error(hataMesaji);
  }

  return data;
}

export const api = {
  giris: (kullaniciAdi, sifre) =>
    request('/auth/giris', {
      method: 'POST',
      body: JSON.stringify({ kullaniciAdi, sifre })
    }),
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
