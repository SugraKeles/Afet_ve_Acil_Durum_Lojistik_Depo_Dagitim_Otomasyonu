import React from 'react';
import {
  LayoutDashboard,
  Boxes,
  ClipboardCheck,
  Truck,
  FileUp,
  LogOut,
  ShieldAlert
} from 'lucide-react';
import { rolEtiketi } from '../utils/etiketler';
import { sekmeGorunurMu } from '../utils/yetkiler';

const MENU_OGELERI = [
  { id: 'dashboard', baslik: 'Dashboard', ikon: LayoutDashboard },
  { id: 'stok', baslik: 'Stok Yönetimi', ikon: Boxes },
  { id: 'talep', baslik: 'Talep Onay Merkezi', ikon: ClipboardCheck },
  { id: 'sevkiyat', baslik: 'Sevkiyat Planlama', ikon: Truck },
  { id: 'veri', baslik: 'Dış Veri Aktarımı', ikon: FileUp }
];

export default function Sidebar({ aktifSekme, onSekmeDegistir, kullanici, onCikis }) {
  return (
    <aside className="w-64 shrink-0 bg-[#1E293B] border-r border-slate-700/70 flex flex-col justify-between min-h-screen">
      <div>
        {/* Marka Başlığı */}
        <div className="p-5 border-b border-slate-700/70">
          <div className="flex items-center gap-2.5">
            <div className="p-2 rounded-lg bg-red-500/15 border border-red-500/30 text-red-400">
              <ShieldAlert className="w-5 h-5" />
            </div>
            <div>
              <h1 className="text-sm font-bold tracking-wide text-slate-100">AFET LOJİSTİK</h1>
              <p className="text-[11px] text-slate-400">Kriz & Depo Kontrol Merkezi</p>
            </div>
          </div>
          <div className="mt-3 px-2.5 py-1.5 rounded-md bg-[#0F172A] border border-slate-700/60 flex items-center justify-between text-[11px]">
            <span className="text-slate-400">Depo #1</span>
            <span className="text-emerald-400 font-medium">SKT Eşik: 7 Gün</span>
          </div>
        </div>

        {/* Navigasyon Menüsü */}
        <nav className="p-3 space-y-1.5">
          {MENU_OGELERI.filter((oge) => sekmeGorunurMu(kullanici.rolId, oge.id)).map((oge) => {
            const Ikon = oge.ikon;
            const aktif = aktifSekme === oge.id;
            return (
              <button
                key={oge.id}
                type="button"
                onClick={() => onSekmeDegistir(oge.id)}
                className={`w-full flex items-center gap-3 px-3.5 py-2.5 rounded-lg text-sm font-medium transition-all ${
                  aktif
                    ? 'bg-blue-600 text-white shadow-lg shadow-blue-600/20'
                    : 'text-slate-300 hover:bg-slate-800 hover:text-white'
                }`}
              >
                <Ikon className="w-4 h-4 shrink-0" />
                <span>{oge.baslik}</span>
              </button>
            );
          })}
        </nav>
      </div>

      {/* Alt Kullanıcı & Çıkış Alanı */}
      <div className="p-4 border-t border-slate-700/70 space-y-3">
        <div className="px-3 py-2.5 rounded-lg bg-[#0F172A] border border-slate-700/60">
          <p className="text-xs font-semibold text-slate-100 truncate">{kullanici.kullaniciAdi}</p>
          <p className="text-[11px] text-orange-400 mt-0.5 truncate">{rolEtiketi(kullanici.rolId)}</p>
        </div>

        <button
          type="button"
          onClick={onCikis}
          className="w-full flex items-center justify-center gap-2 px-3 py-2 rounded-lg text-xs font-semibold text-red-400 bg-red-500/10 hover:bg-red-500/20 border border-red-500/25 transition-colors"
        >
          <LogOut className="w-4 h-4" />
          <span>Oturumu Kapat</span>
        </button>
      </div>
    </aside>
  );
}
