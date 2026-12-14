import React, { useState } from 'react';
import { PlusCircle, Search, ArrowUpRight } from 'lucide-react';
import { depolar, stokPartileriMock } from '../data/mockData';
import StatusBadge from '../components/StatusBadge';

export default function StokView({ onBilgiGoster }) {
  const [arama, setArama] = useState('');
  const [kategoriFiltre, setKategoriFiltre] = useState('Tumu');
  const [form, setForm] = useState({
    barkod: '869012345001',
    malzemeAdi: 'Acil Gıda Kumanyası',
    kategori: 'Gida',
    depo: depolar[0].ad,
    rafKodu: 'A-12',
    miktar: 150,
    birimHacim: 0.25,
    kritikEsik: 50,
    skt: '2027-06-15'
  });

  const filtrelenmisStok = stokPartileriMock.filter((item) => {
    const aramaUyumu =
      item.malzemeAdi.toLowerCase().includes(arama.toLowerCase()) ||
      item.barkod.includes(arama) ||
      item.rafKodu.toLowerCase().includes(arama.toLowerCase());
    const kategoriUyumu = kategoriFiltre === 'Tumu' || item.kategori === kategoriFiltre;
    return aramaUyumu && kategoriUyumu;
  });

  const handleStokEkle = (e) => {
    e.preventDefault();
    onBilgiGoster(
      'Stok Girişi Tetiklendi',
      "Adım 3: .NET API Facade endpoint'ine bağlanacak (Depo hacim m³ kontrolü ve parti kaydı)."
    );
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
            onClick={() =>
              onBilgiGoster(
                'Strategy Önizleme',
                "Adım 3: .NET API Facade endpoint'ine bağlanacak (FEFO / Acil Öncelik / FIFO çıkış stratejisi)."
              )
            }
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
              value={form.depo}
              onChange={(e) => setForm({ ...form, depo: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              {depolar.map((d) => (
                <option key={d.id} value={d.ad}>{d.ad}</option>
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
              value={form.skt}
              onChange={(e) => setForm({ ...form, skt: e.target.value })}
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
                const kritikMi = parti.miktar < parti.kritikEsik;
                return (
                  <tr key={parti.id} className="hover:bg-slate-800/50 transition-colors">
                    <td className="py-3 px-3 font-mono text-xs text-blue-400">{parti.id}</td>
                    <td className="py-3 px-3">
                      <p className="font-medium text-slate-100">{parti.malzemeAdi}</p>
                      <p className="text-[11px] text-slate-400">{parti.barkod}</p>
                    </td>
                    <td className="py-3 px-3 text-slate-300">{parti.kategori}</td>
                    <td className="py-3 px-3 text-slate-300">
                      <span>{parti.depo}</span>
                      <span className="ml-2 text-xs text-slate-400">({parti.rafKodu})</span>
                    </td>
                    <td className="py-3 px-3 font-semibold text-slate-100">{parti.miktar} Koli</td>
                    <td className="py-3 px-3 text-slate-300">{parti.skt || '-'}</td>
                    <td className="py-3 px-3">
                      <StatusBadge label={kritikMi ? 'KRİTİK' : 'Stokta Uygun'} />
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
