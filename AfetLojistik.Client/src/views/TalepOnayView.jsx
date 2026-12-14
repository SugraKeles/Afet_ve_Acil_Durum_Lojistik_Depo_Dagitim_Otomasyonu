import React, { useState } from 'react';
import { CheckCircle2, XCircle, Send } from 'lucide-react';
import { yardimTalepleriMock } from '../data/mockData';
import StatusBadge from '../components/StatusBadge';

export default function TalepOnayView({ onBilgiGoster }) {
  const [aciliyetFiltre, setAciliyetFiltre] = useState('Tumu');
  const [form, setForm] = useState({
    bolge: 'Hatay / Defne Sahra Merkezi',
    malzeme: 'Acil Tıbbi Müdahale Seti',
    miktar: 120,
    aciliyet: 'Kritik'
  });

  const filtrelenmisTalepler = yardimTalepleriMock.filter(
    (t) => aciliyetFiltre === 'Tumu' || t.aciliyet === aciliyetFiltre
  );

  const handleTalepOlustur = (e) => {
    e.preventDefault();
    onBilgiGoster(
      'Saha Talebi Oluşturma',
      "Adım 3: .NET API Facade endpoint'ine bağlanacak (Chain of Responsibility onay akışı başlatılacak)."
    );
  };

  return (
    <div className="space-y-6">
      {/* Talep Oluşturma Formu */}
      <form
        onSubmit={handleTalepOlustur}
        className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5"
      >
        <h2 className="text-base font-bold text-slate-100">Yeni Saha Yardım Talebi</h2>
        <p className="text-xs text-slate-400 mt-0.5 mb-4">
          Onay hiyerarşisi: Saha Sorumlusu (0-50) → Depo Müdürü (51-250) → Afet Bölge Koordinatörü (250+ / Kritik Tıbbi)
        </p>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Talep Eden Afet Bölgesi</label>
            <input
              type="text"
              value={form.bolge}
              onChange={(e) => setForm({ ...form, bolge: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Talep Edilen Malzeme</label>
            <select
              value={form.malzeme}
              onChange={(e) => setForm({ ...form, malzeme: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option>Acil Tıbbi Müdahale Seti</option>
              <option>Kışlık Aile Çadırı (16 m²)</option>
              <option>Bebek Maması (0-6 Ay)</option>
              <option>Termal Battaniye (10lu Paket)</option>
              <option>İçme Suyu (5L x 4)</option>
            </select>
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">İstenen Miktar (Koli)</label>
            <input
              type="number"
              min="1"
              value={form.miktar}
              onChange={(e) => setForm({ ...form, miktar: Number(e.target.value) })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Aciliyet Seviyesi</label>
            <select
              value={form.aciliyet}
              onChange={(e) => setForm({ ...form, aciliyet: e.target.value })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option value="Kritik">Kritik</option>
              <option value="Yuksek">Yüksek</option>
              <option value="Normal">Normal</option>
            </select>
          </div>
        </div>

        <div className="mt-4 flex justify-end">
          <button
            type="submit"
            className="inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-semibold bg-blue-600 hover:bg-blue-500 text-white transition-colors"
          >
            <Send className="w-4 h-4" />
            <span>Talebi Onay Zincirine Gönder</span>
          </button>
        </div>
      </form>

      {/* Talepler Listesi */}
      <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <h3 className="text-base font-bold text-slate-100">Gelen Saha Talepleri</h3>
          <select
            value={aciliyetFiltre}
            onChange={(e) => setAciliyetFiltre(e.target.value)}
            className="bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
          >
            <option value="Tumu">Tüm Aciliyet Seviyeleri</option>
            <option value="Kritik">Kritik</option>
            <option value="Yuksek">Yüksek</option>
            <option value="Normal">Normal</option>
          </select>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                <th className="py-3 px-3">Talep No</th>
                <th className="py-3 px-3">Bölge</th>
                <th className="py-3 px-3">Malzeme</th>
                <th className="py-3 px-3">Miktar</th>
                <th className="py-3 px-3">Aciliyet</th>
                <th className="py-3 px-3">Onay Durumu</th>
                <th className="py-3 px-3">Yetkili Makam</th>
                <th className="py-3 px-3 text-right">İşlemler</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {filtrelenmisTalepler.map((talep) => (
                <tr key={talep.id} className="hover:bg-slate-800/50 transition-colors">
                  <td className="py-3 px-3 font-mono text-xs text-blue-400">{talep.id}</td>
                  <td className="py-3 px-3 font-medium text-slate-100">{talep.bolge}</td>
                  <td className="py-3 px-3 text-slate-300">{talep.malzeme}</td>
                  <td className="py-3 px-3 font-semibold text-slate-100">{talep.miktar} Koli</td>
                  <td className="py-3 px-3">
                    <StatusBadge label={talep.aciliyet} />
                  </td>
                  <td className="py-3 px-3">
                    <StatusBadge label={talep.onayDurumu} />
                  </td>
                  <td className="py-3 px-3 text-xs text-slate-300">{talep.yetkiliMakam}</td>
                  <td className="py-3 px-3 text-right space-x-2 whitespace-nowrap">
                    <button
                      type="button"
                      onClick={() =>
                        onBilgiGoster(
                          `Talep Onayı (${talep.id})`,
                          "Adım 3: .NET API Facade endpoint'ine bağlanacak (Chain of Responsibility onayı)."
                        )
                      }
                      className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-500/15 text-emerald-400 border border-emerald-500/30 hover:bg-emerald-500/25"
                    >
                      <CheckCircle2 className="w-3.5 h-3.5" />
                      <span>Onayla</span>
                    </button>
                    <button
                      type="button"
                      onClick={() =>
                        onBilgiGoster(
                          `Talep Reddi (${talep.id})`,
                          "Adım 3: .NET API Facade endpoint'ine bağlanacak."
                        )
                      }
                      className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-red-500/15 text-red-400 border border-red-500/30 hover:bg-red-500/25"
                    >
                      <XCircle className="w-3.5 h-3.5" />
                      <span>Reddet</span>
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
