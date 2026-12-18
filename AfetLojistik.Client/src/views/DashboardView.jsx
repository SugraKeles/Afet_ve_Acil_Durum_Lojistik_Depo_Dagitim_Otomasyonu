import React, { useEffect, useState } from 'react';
import { Package, AlertTriangle, Clock, Truck, BellRing, RefreshCw } from 'lucide-react';
import { api } from '../services/api';
import StatusBadge from '../components/StatusBadge';

const KPI_IKONLARI = {
  'toplam-stok': Package,
  'kritik-urun': AlertTriangle,
  'skt-yakin': Clock,
  'aktif-sevkiyat': Truck
};

const KPI_RENK_SINIFLARI = {
  blue: 'border-l-blue-500 text-blue-400',
  red: 'border-l-red-500 text-red-400',
  orange: 'border-l-orange-500 text-orange-400',
  emerald: 'border-l-emerald-500 text-emerald-400'
};

export default function DashboardView({ onBilgiGoster }) {
  const [veri, setVeri] = useState(null);
  const [yukleniyor, setYukleniyor] = useState(true);

  const verileriYukle = async () => {
    setYukleniyor(true);
    try {
      const sonuc = await api.getDashboard();
      setVeri(sonuc);
    } catch (err) {
      onBilgiGoster?.('Dashboard Yüklenemedi', err.message, 'hata');
    } finally {
      setYukleniyor(false);
    }
  };

  useEffect(() => {
    verileriYukle();
  }, []);

  const kpis = veri?.kpis || [];
  const ozetKayitlar = veri?.ozetKayitlar || [];
  const kritikUyarilar = veri?.kritikUyarilar || [];

  return (
    <div className="space-y-6">
      {/* 4 Özet KPI Kartı */}
      <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4">
        {kpis.map((kpi) => {
          const Ikon = KPI_IKONLARI[kpi.id] || Package;
          const renkSinifi = KPI_RENK_SINIFLARI[kpi.renk] || KPI_RENK_SINIFLARI.blue;
          return (
            <div
              key={kpi.id}
              className={`bg-[#1E293B] border border-slate-700/70 border-l-4 ${renkSinifi} rounded-xl p-5 shadow-md`}
            >
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold uppercase tracking-wider text-slate-400">
                  {kpi.baslik}
                </span>
                <Ikon className="w-5 h-5 opacity-90" />
              </div>
              <p className="text-2xl font-bold text-slate-100 mt-2">{kpi.deger}</p>
              <p className="text-xs mt-1.5 opacity-90">{kpi.altBilgi}</p>
            </div>
          );
        })}
      </div>

      {/* Orta Tablo ve Sağ Canlı Kritik Uyarı Akışı */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
          <div className="flex items-center justify-between mb-4">
            <div>
              <h2 className="text-base font-bold text-slate-100">Güncel Stok ve Sevkiyat Özeti</h2>
              <p className="text-xs text-slate-400 mt-0.5">SQLite veritabanından canlı lojistik hareketleri</p>
            </div>
            <button
              type="button"
              onClick={verileriYukle}
              className="inline-flex items-center gap-1.5 text-xs px-2.5 py-1.5 rounded-md bg-[#0F172A] text-slate-300 border border-slate-700 hover:border-blue-500 transition-colors"
            >
              <RefreshCw className={`w-3.5 h-3.5 ${yukleniyor ? 'animate-spin' : ''}`} />
              <span>Yenile</span>
            </button>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                  <th className="py-3 px-3">Kod</th>
                  <th className="py-3 px-3">Malzeme Adı</th>
                  <th className="py-3 px-3">Hedef / Raf</th>
                  <th className="py-3 px-3">Miktar</th>
                  <th className="py-3 px-3">Durum</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800 text-sm">
                {ozetKayitlar.map((kayit) => (
                  <tr key={kayit.kod} className="hover:bg-slate-800/50 transition-colors">
                    <td className="py-3 px-3 font-mono text-xs text-blue-400">{kayit.kod}</td>
                    <td className="py-3 px-3 font-medium text-slate-100">{kayit.malzeme}</td>
                    <td className="py-3 px-3 text-slate-300">{kayit.konum}</td>
                    <td className="py-3 px-3 text-slate-200">{kayit.miktar}</td>
                    <td className="py-3 px-3">
                      <StatusBadge label={kayit.durum} />
                    </td>
                  </tr>
                ))}
                {!yukleniyor && ozetKayitlar.length === 0 && (
                  <tr>
                    <td colSpan="5" className="py-6 text-center text-xs text-slate-400">
                      Kayıt bulunamadı.
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </div>

        {/* Sağ Panel: Canlı Kritik Uyarılar */}
        <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5 flex flex-col">
          <div className="flex items-center gap-2 mb-4">
            <BellRing className="w-5 h-5 text-red-400" />
            <div>
              <h2 className="text-base font-bold text-red-400">Canlı Kritik Uyarılar</h2>
              <p className="text-[11px] text-slate-400">Observer desenine bağlı bildirim akışı</p>
            </div>
          </div>

          <div className="space-y-3 overflow-y-auto pr-1">
            {kritikUyarilar.map((uyari, idx) => (
              <div
                key={`${uyari.partiId}-${idx}`}
                className="p-3.5 rounded-lg bg-[#0F172A] border border-slate-700/80 hover:border-red-500/40 transition-colors"
              >
                <div className="flex items-center justify-between gap-2 mb-1.5">
                  <StatusBadge label={uyari.seviye} />
                  <span className="text-[11px] text-slate-500">{uyari.zaman}</span>
                </div>
                <p className="text-sm font-semibold text-slate-100">{uyari.baslik}</p>
                <p className="text-xs text-slate-400 mt-1">{uyari.detay}</p>
              </div>
            ))}
            {!yukleniyor && kritikUyarilar.length === 0 && (
              <p className="text-xs text-slate-400">Aktif kritik uyarı bulunmuyor.</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
