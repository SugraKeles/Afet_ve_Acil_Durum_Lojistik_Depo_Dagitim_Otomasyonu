import React from 'react';
import { durumEtiketi } from '../utils/etiketler';

const DURUM_STILLERI = {
  // Kritik / Kırmızı
  'Kritik': 'bg-red-500/15 text-red-400 border-red-500/30',
  'KRİTİK': 'bg-red-500/15 text-red-400 border-red-500/30',
  'Reddedildi': 'bg-red-500/15 text-red-400 border-red-500/30',
  'SKT < 4 Gün': 'bg-red-500/15 text-red-400 border-red-500/30',
  'SKT < 4 GÜN': 'bg-red-500/15 text-red-400 border-red-500/30',
  'SKT UYARISI': 'bg-orange-500/15 text-orange-400 border-orange-500/30',

  // Yüksek / Turuncu / Sarı / Mor
  'Yuksek': 'bg-orange-500/15 text-orange-400 border-orange-500/30',
  'YÜKSEK': 'bg-orange-500/15 text-orange-400 border-orange-500/30',
  'SKT < 6 GÜN': 'bg-orange-500/15 text-orange-400 border-orange-500/30',
  'Bekliyor': 'bg-amber-500/15 text-amber-400 border-amber-500/30',
  'UstMakamaAktarildi': 'bg-orange-500/15 text-orange-400 border-orange-500/30',
  'Hazirlaniyor': 'bg-violet-500/15 text-violet-300 border-violet-500/30',
  'Hazırlanıyor': 'bg-violet-500/15 text-violet-300 border-violet-500/30',

  // Mavi / Bilgi
  'Yolda': 'bg-blue-500/15 text-blue-400 border-blue-500/30',
  'Normal': 'bg-sky-500/15 text-sky-400 border-sky-500/30',

  // Onaylı / Yeşil
  'Onaylandi': 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30',
  'TeslimEdildi': 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30',
  'Teslim Edildi': 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30',
  'Stokta Uygun': 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30',
  'Şema Uyumlu': 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30'
};

export default function StatusBadge({ label }) {
  const stil = DURUM_STILLERI[label] || 'bg-slate-700/60 text-slate-300 border-slate-600';

  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold border ${stil}`}>
      {durumEtiketi(label)}
    </span>
  );
}
