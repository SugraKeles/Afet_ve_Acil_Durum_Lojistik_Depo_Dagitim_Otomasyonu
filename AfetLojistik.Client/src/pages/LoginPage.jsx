import React, { useState } from 'react';
import { ShieldAlert, Lock, User, BadgeCheck } from 'lucide-react';
import { roller } from '../data/mockData';

export default function LoginPage({ onGiris }) {
  const [kullaniciAdi, setKullaniciAdi] = useState('koordinator.ahmet');
  const [sifre, setSifre] = useState('123456');
  const [rolId, setRolId] = useState('AfetKoordinatoru');

  const handleSubmit = (e) => {
    e.preventDefault();
    const seciliRol = roller.find((r) => r.id === rolId) || roller[0];
    onGiris({
      kullaniciAdi: kullaniciAdi.trim() || 'Operatör',
      rolId: seciliRol.id,
      rolAd: seciliRol.ad
    });
  };

  return (
    <div className="min-h-screen bg-[#0F172A] flex items-center justify-center p-4 relative overflow-hidden">
      {/* Arka plan kriz vurgu ışıkları */}
      <div className="absolute -top-28 -left-28 w-96 h-96 bg-blue-600/10 rounded-full blur-3xl pointer-events-none" />
      <div className="absolute -bottom-28 -right-28 w-96 h-96 bg-red-600/10 rounded-full blur-3xl pointer-events-none" />

      <div className="w-full max-w-md bg-[#1E293B] border border-slate-700/80 rounded-2xl shadow-2xl overflow-hidden relative z-10">
        <div className="h-1.5 bg-gradient-to-r from-red-500 via-orange-500 to-blue-500" />

        <div className="p-8">
          <div className="flex items-center gap-3 mb-6">
            <div className="p-3 rounded-xl bg-red-500/15 border border-red-500/30 text-red-400">
              <ShieldAlert className="w-6 h-6" />
            </div>
            <div>
              <h1 className="text-xl font-bold text-slate-100">Afet Lojistik Merkezi</h1>
              <p className="text-xs text-slate-400 mt-0.5">Depo & Acil Durum Dağıtım Otomasyonu</p>
            </div>
          </div>

          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-slate-300 mb-1.5">
                Kullanıcı Adı
              </label>
              <div className="relative">
                <User className="w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" />
                <input
                  type="text"
                  value={kullaniciAdi}
                  onChange={(e) => setKullaniciAdi(e.target.value)}
                  className="w-full bg-[#0F172A] border border-slate-700 rounded-lg pl-9 pr-3 py-2.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
                  placeholder="kullanici.adi"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-300 mb-1.5">
                Şifre
              </label>
              <div className="relative">
                <Lock className="w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" />
                <input
                  type="password"
                  value={sifre}
                  onChange={(e) => setSifre(e.target.value)}
                  className="w-full bg-[#0F172A] border border-slate-700 rounded-lg pl-9 pr-3 py-2.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
                  placeholder="••••••••"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-300 mb-1.5">
                Yetki Rolü
              </label>
              <div className="relative">
                <BadgeCheck className="w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" />
                <select
                  value={rolId}
                  onChange={(e) => setRolId(e.target.value)}
                  className="w-full bg-[#0F172A] border border-slate-700 rounded-lg pl-9 pr-3 py-2.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
                >
                  {roller.map((rol) => (
                    <option key={rol.id} value={rol.id}>
                      {rol.ad}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <button
              type="submit"
              className="w-full mt-2 bg-blue-600 hover:bg-blue-500 text-white font-semibold py-2.5 rounded-lg text-sm transition-colors shadow-lg shadow-blue-600/25"
            >
              Sisteme Giriş Yap
            </button>
          </form>

          <p className="text-[11px] text-slate-400 text-center mt-5">
            Adım 2 Görsel Kabuk • Kimlik doğrulama Adım 3&apos;te .NET 8 Web API ile bağlanacaktır.
          </p>
        </div>
      </div>
    </div>
  );
}
