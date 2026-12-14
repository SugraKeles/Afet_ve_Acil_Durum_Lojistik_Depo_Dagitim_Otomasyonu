import React, { useState } from 'react';
import { Truck, PlayCircle, CheckCheck, Snowflake } from 'lucide-react';
import { depolar, sevkiyatlarMock, yardimTalepleriMock } from '../data/mockData';
import StatusBadge from '../components/StatusBadge';

export default function SevkiyatView({ onBilgiGoster }) {
  const [form, setForm] = useState({
    talepId: yardimTalepleriMock[0].id,
    depo: depolar[1].ad,
    hedefBolge: 'Kahramanmaraş / Pazarcık',
    aracTipi: 'Tır',
    plaka: '06 AFD 402',
    kapasiteM3: 85,
    sogukZincir: false
  });

  const handleOlustur = (e) => {
    e.preventDefault();
    onBilgiGoster(
      'Sevkiyat Paketi Oluşturma',
      "Adım 3: .NET API Facade endpoint'ine bağlanacak (Builder + Strategy stok çıkışı + araç kapasite kontrolü)."
    );
  };

  return (
    <div className="space-y-6">
      {/* Sevkiyat Planlama Formu */}
      <form
        onSubmit={handleOlustur}
        className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5"
      >
        <h2 className="text-base font-bold text-slate-100">Akıllı Sevkiyat & Araç Yükleme Planı</h2>
        <p className="text-xs text-slate-400 mt-0.5 mb-4">
          SevkiyatPaketiBuilder ve Facade üzerinden kapasite ve soğuk zincir uyumlu manifesto oluşturma
        </p>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Onaylı Talep</label>
            <select
              value={form.talepId}
              onChange={(e) => setForm({ ...form, talepId: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              {yardimTalepleriMock.map((t) => (
                <option key={t.id} value={t.id}>
                  {t.id} — {t.bolge} ({t.miktar} Koli)
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Çıkış Deposu</label>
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
            <label className="block text-xs font-semibold text-slate-400 mb-1">Hedef Afet Bölgesi</label>
            <input
              type="text"
              value={form.hedefBolge}
              onChange={(e) => setForm({ ...form, hedefBolge: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Araç Tipi</label>
            <select
              value={form.aracTipi}
              onChange={(e) => setForm({ ...form, aracTipi: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option>Tır</option>
              <option>Kamyon</option>
              <option>Soğuk Hava Aracı</option>
              <option>Panelvan</option>
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Araç Plakası & Kapasite (m³)</label>
            <div className="flex gap-2">
              <input
                type="text"
                value={form.plaka}
                onChange={(e) => setForm({ ...form, plaka: e.target.value })}
                className="w-3/5 bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
              <input
                type="number"
                min="5"
                max="120"
                value={form.kapasiteM3}
                onChange={(e) => setForm({ ...form, kapasiteM3: Number(e.target.value) })}
                className="w-2/5 bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
            </div>
          </div>

          <div className="flex items-end pb-1">
            <label className="inline-flex items-center gap-2.5 cursor-pointer select-none px-3 py-2 rounded-lg bg-[#0F172A] border border-slate-700 w-full">
              <input
                type="checkbox"
                checked={form.sogukZincir}
                onChange={(e) => setForm({ ...form, sogukZincir: e.target.checked })}
                className="rounded border-slate-600 bg-slate-800 text-blue-500 focus:ring-blue-500"
              />
              <Snowflake className="w-4 h-4 text-sky-400" />
              <span className="text-xs font-semibold text-slate-200">Soğuk Zincir (+2°C / +8°C)</span>
            </label>
          </div>
        </div>

        <div className="mt-4 flex justify-end">
          <button
            type="submit"
            className="inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-semibold bg-blue-600 hover:bg-blue-500 text-white transition-colors"
          >
            <Truck className="w-4 h-4" />
            <span>Sevkiyat Paketi Oluştur</span>
          </button>
        </div>
      </form>

      {/* Sevkiyatlar Tablosu */}
      <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
        <h3 className="text-base font-bold text-slate-100 mb-4">Sevkiyat Yaşam Döngüsü (State Deseni)</h3>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                <th className="py-3 px-3">Sevkiyat</th>
                <th className="py-3 px-3">Hedef Bölge</th>
                <th className="py-3 px-3">Araç & Plaka</th>
                <th className="py-3 px-3">Kapasite</th>
                <th className="py-3 px-3">Durum</th>
                <th className="py-3 px-3 text-right">Durum Geçişi</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {sevkiyatlarMock.map((svk) => (
                <tr key={svk.id} className="hover:bg-slate-800/50 transition-colors">
                  <td className="py-3 px-3">
                    <p className="font-mono text-xs text-blue-400">{svk.id}</p>
                    <p className="text-[11px] text-slate-400">{svk.talepId}</p>
                  </td>
                  <td className="py-3 px-3 font-medium text-slate-100">{svk.hedefBolge}</td>
                  <td className="py-3 px-3 text-slate-300">
                    <span>{svk.aracTipi}</span>
                    <span className="ml-2 font-mono text-xs text-slate-400">({svk.plaka})</span>
                  </td>
                  <td className="py-3 px-3 text-slate-300">{svk.kapasiteM3} m³</td>
                  <td className="py-3 px-3">
                    <StatusBadge label={svk.durum} />
                  </td>
                  <td className="py-3 px-3 text-right space-x-2 whitespace-nowrap">
                    <button
                      type="button"
                      onClick={() =>
                        onBilgiGoster(
                          `Yola Çıkar (${svk.id})`,
                          "Adım 3: .NET API Facade endpoint'ine bağlanacak (State geçişi: Hazırlanıyor -> Yolda)."
                        )
                      }
                      className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-orange-500/15 text-orange-400 border border-orange-500/30 hover:bg-orange-500/25"
                    >
                      <PlayCircle className="w-3.5 h-3.5" />
                      <span>Yola Çıkar</span>
                    </button>
                    <button
                      type="button"
                      onClick={() =>
                        onBilgiGoster(
                          `Teslim Et (${svk.id})`,
                          "Adım 3: .NET API Facade endpoint'ine bağlanacak (State geçişi: Yolda -> Teslim Edildi)."
                        )
                      }
                      className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-500/15 text-emerald-400 border border-emerald-500/30 hover:bg-emerald-500/25"
                    >
                      <CheckCheck className="w-3.5 h-3.5" />
                      <span>Teslim Edildi</span>
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
