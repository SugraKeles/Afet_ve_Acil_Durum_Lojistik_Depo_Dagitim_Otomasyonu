import React, { useEffect, useState } from 'react';
import { PlusCircle, Search, ArrowUpRight } from 'lucide-react';
import { api } from '../services/api';
import StatusBadge from '../components/StatusBadge';
import { kategoriEtiketi } from '../utils/etiketler';

export default function StokView({ onBilgiGoster }) {
  const [partiler, setPartiler] = useState([]);
  const [depolar, setDepolar] = useState([]);
  const [stratejiOnizleme, setStratejiOnizleme] = useState(null);
  const [arama, setArama] = useState('');
  const [kategoriFiltre, setKategoriFiltre] = useState('Tumu');
  const [form, setForm] = useState({
    barkod: '869012345001',
    malzemeAdi: 'Acil Gıda Kumanyası',
    kategori: 'Gida',
    depoId: 1,
    rafKodu: 'A-12',
    miktar: 150,
    birimHacim: 0.25,
    kritikEsik: 50,
    sonKullanmaTarihi: '2027-06-15'
  });

  const verileriYukle = async () => {
    try {
      const [stokListesi, dashboardVeri] = await Promise.all([
        api.getStok(),
        api.getDashboard()
      ]);
      setPartiler(stokListesi || []);
      setDepolar(dashboardVeri?.depolar || []);
    } catch (err) {
      onBilgiGoster('Stok Verisi Alınamadı', err.message, 'hata');
    }
  };

  useEffect(() => {
    verileriYukle();
  }, []);

  const filtrelenmisStok = partiler.filter((item) => {
    const aramaUyumu =
      item.malzemeAdi.toLowerCase().includes(arama.toLowerCase()) ||
      item.barkod.includes(arama) ||
      item.rafKodu.toLowerCase().includes(arama.toLowerCase());
    const kategoriUyumu = kategoriFiltre === 'Tumu' || item.kategori === kategoriFiltre;
    return aramaUyumu && kategoriUyumu;
  });

  const handleStokEkle = async (e) => {
    e.preventDefault();
    try {
      const eklenen = await api.createStok({
        barkod: form.barkod,
        malzemeAdi: form.malzemeAdi,
        kategori: form.kategori,
        depoId: Number(form.depoId),
        miktar: Number(form.miktar),
        birimHacim: Number(form.birimHacim),
        kritikEsik: Number(form.kritikEsik),
        rafKodu: form.rafKodu,
        sonKullanmaTarihi: form.sonKullanmaTarihi || null
      });
      await verileriYukle();
      onBilgiGoster(
        'Stok Partisi Kaydedildi',
        `${eklenen.partiKodu} (${eklenen.malzemeAdi}) veritabanına eklendi.`,
        'basari'
      );
    } catch (err) {
      onBilgiGoster('Stok Eklenemedi', err.message, 'hata');
    }
  };

  const handleStratejiOnizle = async () => {
    try {
      const seciliKategori = kategoriFiltre === 'Tumu' ? form.kategori : kategoriFiltre;
      const sonuc = await api.getStratejiOnizleme(seciliKategori, form.miktar);
      setStratejiOnizleme(sonuc);
      onBilgiGoster(
        `Strateji: ${sonuc.secilenStrateji}`,
        `${kategoriEtiketi(sonuc.kategori)} kategorisi için ${sonuc.secilenPartiler.length} parti çıkış sırasına alındı.`,
        'bilgi'
      );
    } catch (err) {
      onBilgiGoster('Strateji Önizleme Hatası', err.message, 'hata');
    }
  };

  return (
    <div className="space-y-6">
      {/* Stok Giriş Formu */}
      <form
        onSubmit={handleStokEkle}
        className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5"
      >
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <div>
            <h2 className="text-base font-bold text-slate-100">Yeni Bağış & Stok Partisi Kabulü</h2>
            <p className="text-xs text-slate-400">Barkod, birim hacim (m³), raf konumu ve SKT bazlı parti girişi</p>
          </div>
          <button
            type="button"
            onClick={handleStratejiOnizle}
            className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-lg text-xs font-semibold bg-blue-600/20 text-blue-400 border border-blue-500/30 hover:bg-blue-600/30 transition-colors"
          >
            <ArrowUpRight className="w-4 h-4" />
            <span>Stok Çıkış Stratejisi Önizle</span>
          </button>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Barkod</label>
            <input
              type="text"
              value={form.barkod}
              onChange={(e) => setForm({ ...form, barkod: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Malzeme Adı</label>
            <input
              type="text"
              value={form.malzemeAdi}
              onChange={(e) => setForm({ ...form, malzemeAdi: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Kategori</label>
            <select
              value={form.kategori}
              onChange={(e) => setForm({ ...form, kategori: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option value="Gida">Gıda</option>
              <option value="Tibbi">İlaç / Tıbbi Malzeme</option>
              <option value="Barinma">Barınma</option>
              <option value="Giyim">Giyim / Hijyen</option>
            </select>
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Hedef Depo</label>
            <select
              value={form.depoId}
              onChange={(e) => setForm({ ...form, depoId: Number(e.target.value) })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              {depolar.map((d) => (
                <option key={d.id} value={d.id}>{d.depoAdi}</option>
              ))}
            </select>
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Miktar (Koli)</label>
            <input
              type="number"
              min="1"
              value={form.miktar}
              onChange={(e) => setForm({ ...form, miktar: Number(e.target.value) })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Birim Hacim (m³)</label>
            <input
              type="number"
              step="0.01"
              min="0.01"
              value={form.birimHacim}
              onChange={(e) => setForm({ ...form, birimHacim: Number(e.target.value) })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Raf Kodu & Kritik Eşik</label>
            <div className="flex gap-2">
              <input
                type="text"
                value={form.rafKodu}
                onChange={(e) => setForm({ ...form, rafKodu: e.target.value })}
                className="w-1/2 bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
                placeholder="Raf"
              />
              <input
                type="number"
                value={form.kritikEsik}
                onChange={(e) => setForm({ ...form, kritikEsik: Number(e.target.value) })}
                className="w-1/2 bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
                placeholder="Eşik"
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Son Kullanma Tarihi</label>
            <input
              type="date"
              value={form.sonKullanmaTarihi}
              onChange={(e) => setForm({ ...form, sonKullanmaTarihi: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
        </div>

        <div className="mt-4 flex justify-end">
          <button
            type="submit"
            className="inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-semibold bg-emerald-600 hover:bg-emerald-500 text-white transition-colors"
          >
            <PlusCircle className="w-4 h-4" />
            <span>Parti Stok Girişi Yap</span>
          </button>
        </div>
      </form>

      {stratejiOnizleme && (
        <div className="bg-[#1E293B] border border-blue-500/40 rounded-xl p-4">
          <div className="flex flex-wrap items-center justify-between gap-2 mb-2">
            <span className="text-sm font-bold text-blue-400">
              Strategy Önizlemesi: {stratejiOnizleme.secilenStrateji} ({kategoriEtiketi(stratejiOnizleme.kategori)})
            </span>
            <button
              type="button"
              onClick={() => setStratejiOnizleme(null)}
              className="text-xs text-slate-400 hover:text-slate-200"
            >
              Kapat
            </button>
          </div>
          <div className="flex flex-wrap gap-2">
            {stratejiOnizleme.secilenPartiler.map((p, idx) => (
              <span
                key={p.id}
                className="text-xs px-3 py-1.5 rounded-lg bg-[#0F172A] border border-slate-700 text-slate-200"
              >
                {idx + 1}. {p.partiKodu} • {p.malzemeAdi} ({p.miktar} Koli)
              </span>
            ))}
          </div>
        </div>
      )}

      {/* Stok Partileri Tablosu */}
      <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <h3 className="text-base font-bold text-slate-100">Mevcut Stok Partileri</h3>
          <div className="flex flex-wrap items-center gap-3">
            <div className="relative">
              <Search className="w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" />
              <input
                type="text"
                value={arama}
                onChange={(e) => setArama(e.target.value)}
                placeholder="Barkod, malzeme veya raf ara..."
                className="bg-[#0F172A] border border-slate-700 rounded-lg pl-9 pr-3 py-1.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
            </div>
            <select
              value={kategoriFiltre}
              onChange={(e) => setKategoriFiltre(e.target.value)}
              className="bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option value="Tumu">Tüm Kategoriler</option>
              <option value="Gida">Gıda</option>
              <option value="Tibbi">Tıbbi</option>
              <option value="Barinma">Barınma</option>
              <option value="Giyim">Giyim</option>
            </select>
          </div>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                <th className="py-3 px-3">Parti No</th>
                <th className="py-3 px-3">Malzeme</th>
                <th className="py-3 px-3">Kategori</th>
                <th className="py-3 px-3">Depo / Raf</th>
                <th className="py-3 px-3">Miktar</th>
                <th className="py-3 px-3">SKT</th>
                <th className="py-3 px-3">Durum</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {filtrelenmisStok.map((parti) => {
                const durumEtiket = parti.kritikMi
                  ? 'KRİTİK'
                  : parti.sktYakinMi
                    ? 'SKT UYARISI'
                    : 'Stokta Uygun';

                return (
                  <tr key={parti.id} className="hover:bg-slate-800/50 transition-colors">
                    <td className="py-3 px-3 font-mono text-xs text-blue-400">{parti.partiKodu}</td>
                    <td className="py-3 px-3">
                      <p className="font-medium text-slate-100">{parti.malzemeAdi}</p>
                      <p className="text-[11px] text-slate-400">{parti.barkod}</p>
                    </td>
                    <td className="py-3 px-3 text-slate-300">{kategoriEtiketi(parti.kategori)}</td>
                    <td className="py-3 px-3 text-slate-300">
                      <span>{parti.depoAdi}</span>
                      <span className="ml-2 text-xs text-slate-400">({parti.rafKodu})</span>
                    </td>
                    <td className="py-3 px-3 font-semibold text-slate-100">{parti.miktar} Koli</td>
                    <td className="py-3 px-3 text-slate-300">
                      {parti.sonKullanmaTarihi ? parti.sonKullanmaTarihi.slice(0, 10) : '-'}
                    </td>
                    <td className="py-3 px-3">
                      <StatusBadge label={durumEtiket} />
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
