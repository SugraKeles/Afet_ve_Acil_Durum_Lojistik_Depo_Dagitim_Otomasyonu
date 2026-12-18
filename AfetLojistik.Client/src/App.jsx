import React, { useState, useRef } from 'react';
import Sidebar from './components/Sidebar';
import Toast from './components/Toast';
import LoginPage from './pages/LoginPage';
import DashboardView from './views/DashboardView';
import StokView from './views/StokView';
import TalepOnayView from './views/TalepOnayView';
import SevkiyatView from './views/SevkiyatView';
import VeriAktarimView from './views/VeriAktarimView';

const SAYFA_BASLIKLARI = {
  dashboard: {
    baslik: 'Kriz ve Lojistik Genel Bakış',
    alt: 'Depo stok sağlığı, aktif sevkiyatlar ve canlı kritik uyarılar'
  },
  stok: {
    baslik: 'Stok ve Bağış Kabul Yönetimi',
    alt: 'Parti bazlı SKT takibi, raf konumlandırma ve m³ doluluk kontrolü'
  },
  talep: {
    baslik: 'Saha Talep ve Onay Merkezi',
    alt: 'Aciliyet öncelikli talepler ve kademeli yetki onay zinciri'
  },
  sevkiyat: {
    baslik: 'Akıllı Sevkiyat ve Araç Planlama',
    alt: 'Araç kapasitesi kontrolü ve sevkiyat yaşam döngüsü yönetimi'
  },
  veri: {
    baslik: 'Dış Kurum Veri Aktarımı',
    alt: 'AFAD, Kızılay ve Belediye CSV/JSON kaynaklarının içe aktarımı'
  }
};

export default function App() {
  const [kullanici, setKullanici] = useState(null);
  const [aktifSekme, setAktifSekme] = useState('dashboard');
  const [toast, setToast] = useState(null);
  const timerRef = useRef(null);

  const bilgiGoster = (baslik, mesaj, tip = 'bilgi') => {
    setToast({ baslik, mesaj, tip });
    if (timerRef.current) clearTimeout(timerRef.current);
    timerRef.current = setTimeout(() => setToast(null), 5000);
  };

  if (!kullanici) {
    return (
      <LoginPage
        onGiris={(bilgi) => {
          setKullanici(bilgi);
          setAktifSekme('dashboard');
        }}
      />
    );
  }

  const ustBilgi = SAYFA_BASLIKLARI[aktifSekme] || SAYFA_BASLIKLARI.dashboard;

  const icerikRender = () => {
    switch (aktifSekme) {
      case 'stok':
        return <StokView onBilgiGoster={bilgiGoster} />;
      case 'talep':
        return <TalepOnayView onBilgiGoster={bilgiGoster} />;
      case 'sevkiyat':
        return <SevkiyatView onBilgiGoster={bilgiGoster} />;
      case 'veri':
        return <VeriAktarimView onBilgiGoster={bilgiGoster} />;
      case 'dashboard':
      default:
        return <DashboardView onBilgiGoster={bilgiGoster} />;
    }
  };

  return (
    <div className="min-h-screen bg-[#0F172A] text-slate-100 flex">
      <Sidebar
        aktifSekme={aktifSekme}
        onSekmeDegistir={setAktifSekme}
        kullanici={kullanici}
        onCikis={() => setKullanici(null)}
      />

      <div className="flex-1 flex flex-col min-w-0">
        {/* Üst Başlık Barı */}
        <header className="bg-[#1E293B]/90 backdrop-blur border-b border-slate-700/70 px-6 py-4 flex flex-wrap items-center justify-between gap-4">
          <div>
            <h2 className="text-lg font-bold text-slate-100">{ustBilgi.baslik}</h2>
            <p className="text-xs text-slate-400 mt-0.5">{ustBilgi.alt}</p>
          </div>
          <div className="flex items-center gap-2 text-xs">
            <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-emerald-500/10 text-emerald-400 border border-emerald-500/25 font-medium">
              <span className="w-2 h-2 rounded-full bg-emerald-400 animate-pulse" />
              Sistem Aktif / API Bağlı
            </span>
          </div>
        </header>

        {/* Dinamik İçerik Alanı */}
        <main className="flex-1 p-6 overflow-y-auto">{icerikRender()}</main>
      </div>

      <Toast toast={toast} onClose={() => setToast(null)} />
    </div>
  );
}
