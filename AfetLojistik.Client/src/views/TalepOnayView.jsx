import React, { useEffect, useState } from 'react';
import { CheckCircle2, XCircle, Send, ChevronDown, ChevronRight } from 'lucide-react';
import { api } from '../services/api';
import StatusBadge from '../components/StatusBadge';
import { durumEtiketi, rolEtiketi } from '../utils/etiketler';
import { kararVerebilirMi } from '../utils/yetkiler';

export default function TalepOnayView({ onBilgiGoster, kullanici }) {
  const talepOlusturabilir = kullanici?.rolId !== 'Operator';

  const [talepler, setTalepler] = useState([]);
  const [sevkiyatlar, setSevkiyatlar] = useState([]);
  const [malzemeler, setMalzemeler] = useState([]);
  const [aciliyetFiltre, setAciliyetFiltre] = useState('Tumu');
  const [durumFiltre, setDurumFiltre] = useState('Tumu');
  const [acikTalepId, setAcikTalepId] = useState(null);
  const [form, setForm] = useState({
    talepEdenBolge: 'Hatay / Defne Sahra Merkezi',
    malzemeId: 5,
    istenenMiktar: 35,
    aciliyetSeviyesi: 'Normal'
  });

  const verileriYukle = async () => {
    try {
      const [talepListesi, sevkiyatListesi, dashboardVeri] = await Promise.all([
        api.getTalepler(),
        api.getSevkiyatlar(),
        api.getDashboard()
      ]);
      setTalepler(talepListesi || []);
      setSevkiyatlar(sevkiyatListesi || []);
      const malzemeList = dashboardVeri?.malzemeler || [];
      setMalzemeler(malzemeList);
      if (malzemeList.length > 0 && !malzemeList.some((m) => m.id === form.malzemeId)) {
        setForm((prev) => ({ ...prev, malzemeId: malzemeList[0].id }));
      }
    } catch (err) {
      onBilgiGoster('Talepler Alınamadı', err.message, 'hata');
    }
  };

  useEffect(() => {
    verileriYukle();
  }, []);

  const sevkiyatliTalepIdleri = new Set(sevkiyatlar.map((s) => s.talepId));

  const filtrelenmisTalepler = talepler.filter((t) => {
    const aciliyetUygun = aciliyetFiltre === 'Tumu' || t.aciliyetSeviyesi === aciliyetFiltre;
    let durumUygun = true;
    if (durumFiltre === 'Bekleyen') {
      durumUygun = t.onayDurumu === 'Bekliyor' || t.onayDurumu === 'UstMakamaAktarildi';
    } else if (durumFiltre === 'Onaylanan') {
      durumUygun = t.onayDurumu === 'Onaylandi';
    } else if (durumFiltre === 'Reddedilen') {
      durumUygun = t.onayDurumu === 'Reddedildi';
    }
    return aciliyetUygun && durumUygun;
  });

  const handleTalepOlustur = async (e) => {
    e.preventDefault();
    try {
      const olusan = await api.createTalep({
        talepEdenBolge: form.talepEdenBolge,
        malzemeId: Number(form.malzemeId),
        istenenMiktar: Number(form.istenenMiktar),
        aciliyetSeviyesi: form.aciliyetSeviyesi
      });
      await verileriYukle();
      onBilgiGoster(
        'Talep Oluşturuldu',
        `${olusan.talepKodu} oluşturuldu. Gereken yetki: ${rolEtiketi(olusan.gerekenOnayRolu)} — onay bekleniyor.`,
        'basari'
      );
    } catch (err) {
      onBilgiGoster('Talep Oluşturulamadı', err.message, 'hata');
    }
  };

  const handleDurumGuncelle = async (talep, yeniDurum) => {
    try {
      const guncel = await api.updateTalepDurum(talep.id, yeniDurum);
      await verileriYukle();
      const ekMesaj =
        yeniDurum === 'Onaylandi'
          ? ' Sevkiyat Planlama ekranında sevkiyata hazır.'
          : '';
      onBilgiGoster(
        'Karar Kaydedildi',
        `${guncel.talepKodu}: ${durumEtiketi(guncel.onayDurumu)} (${guncel.onaylayanKullanici}).${ekMesaj}`,
        yeniDurum === 'Reddedildi' ? 'bilgi' : 'basari'
      );
    } catch (err) {
      onBilgiGoster('İşlem Hatası', err.message, 'hata');
    }
  };

  const pasifDurumMetni = (talep, sevkiyatiVarMi) => {
    if (sevkiyatiVarMi) return 'Sevkiyatta';
    if (talep.onayDurumu === 'Reddedildi') return 'Sonuçlandı';
    return 'Sevkiyat bekliyor';
  };

  return (
    <div className="space-y-6">
      {/* Talep Oluşturma Formu */}
      {talepOlusturabilir && (
        <form
          onSubmit={handleTalepOlustur}
          className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5"
        >
          <h2 className="text-base font-bold text-slate-100">Yeni Saha Yardım Talebi</h2>
          <p className="text-xs text-slate-400 mt-0.5 mb-4">
            Talep, miktarına ve kritikliğine göre zincirle ilgili yetkiliye yönlendirilir; yetkili onaylayınca sevkiyata hazır olur.
          </p>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <div>
              <label className="block text-xs font-semibold text-slate-400 mb-1">Talep Eden Afet Bölgesi</label>
              <input
                type="text"
                value={form.talepEdenBolge}
                onChange={(e) => setForm({ ...form, talepEdenBolge: e.target.value })}
                className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-400 mb-1">Talep Edilen Malzeme</label>
              <select
                value={form.malzemeId}
                onChange={(e) => setForm({ ...form, malzemeId: Number(e.target.value) })}
                className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              >
                {malzemeler.map((m) => (
                  <option key={m.id} value={m.id}>{m.malzemeAdi}</option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-400 mb-1">İstenen Miktar (Koli)</label>
              <input
                type="number"
                min="1"
                value={form.istenenMiktar}
                onChange={(e) => setForm({ ...form, istenenMiktar: Number(e.target.value) })}
                className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-400 mb-1">Aciliyet Seviyesi</label>
              <select
                value={form.aciliyetSeviyesi}
                onChange={(e) => setForm({ ...form, aciliyetSeviyesi: e.target.value })}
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
      )}

      {/* Talepler Listesi */}
      <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <h3 className="text-base font-bold text-slate-100">Gelen Saha Talepleri</h3>
          <div className="flex flex-wrap items-center gap-2">
            <select
              value={durumFiltre}
              onChange={(e) => setDurumFiltre(e.target.value)}
              className="bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-1.5 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option value="Tumu">Tüm Durumlar</option>
              <option value="Bekleyen">Bekleyen</option>
              <option value="Onaylanan">Onaylanan</option>
              <option value="Reddedilen">Reddedilen</option>
            </select>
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
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                <th className="py-3 px-2 w-8" />
                <th className="py-3 px-3">Talep No</th>
                <th className="py-3 px-3">Bölge</th>
                <th className="py-3 px-3">Malzeme</th>
                <th className="py-3 px-3">Miktar</th>
                <th className="py-3 px-3">Aciliyet</th>
                <th className="py-3 px-3">Onay Durumu</th>
                <th className="py-3 px-3">Gereken Yetki</th>
                <th className="py-3 px-3">Karar</th>
                <th className="py-3 px-3 text-right">İşlemler</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {filtrelenmisTalepler.map((talep) => {
                const sevkiyatiVarMi = sevkiyatliTalepIdleri.has(talep.id);
                const bekliyorMu =
                  talep.onayDurumu === 'Bekliyor' || talep.onayDurumu === 'UstMakamaAktarildi';
                const yetkiliMi = kararVerebilirMi(kullanici?.rolId, talep.gerekenOnayRolu);
                const acikMi = acikTalepId === talep.id;
                const kararVerildiMi =
                  talep.onaylayanKullanici && talep.onaylayanKullanici !== '-';

                return (
                  <React.Fragment key={talep.id}>
                    <tr className="hover:bg-slate-800/50 transition-colors">
                      <td className="py-3 px-2">
                        <button
                          type="button"
                          onClick={() => setAcikTalepId(acikMi ? null : talep.id)}
                          className="p-1 rounded text-slate-400 hover:text-slate-100 hover:bg-slate-700/60"
                          aria-label="Zincir izini göster"
                        >
                          {acikMi ? (
                            <ChevronDown className="w-4 h-4" />
                          ) : (
                            <ChevronRight className="w-4 h-4" />
                          )}
                        </button>
                      </td>
                      <td className="py-3 px-3 font-mono text-xs text-blue-400">{talep.talepKodu}</td>
                      <td className="py-3 px-3 font-medium text-slate-100">{talep.talepEdenBolge}</td>
                      <td className="py-3 px-3 text-slate-300">{talep.malzemeAdi}</td>
                      <td className="py-3 px-3 font-semibold text-slate-100">{talep.istenenMiktar} Koli</td>
                      <td className="py-3 px-3">
                        <StatusBadge label={talep.aciliyetSeviyesi} />
                      </td>
                      <td className="py-3 px-3">
                        <StatusBadge label={talep.onayDurumu} />
                      </td>
                      <td className="py-3 px-3 text-xs text-slate-300">
                        {rolEtiketi(talep.gerekenOnayRolu)}
                      </td>
                      <td className="py-3 px-3 text-xs text-slate-300">
                        {kararVerildiMi ? (
                          <div>
                            <p className="font-medium text-slate-200">{talep.onaylayanKullanici}</p>
                            {talep.kararTarihi && (
                              <p className="text-[11px] text-slate-400">
                                {talep.kararTarihi.slice(0, 10)}
                              </p>
                            )}
                          </div>
                        ) : (
                          <span className="text-slate-400">—</span>
                        )}
                      </td>
                      <td className="py-3 px-3 text-right space-x-2 whitespace-nowrap">
                        {bekliyorMu && yetkiliMi && (
                          <>
                            <button
                              type="button"
                              onClick={() => handleDurumGuncelle(talep, 'Onaylandi')}
                              className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-500/15 text-emerald-400 border border-emerald-500/30 hover:bg-emerald-500/25"
                            >
                              <CheckCircle2 className="w-3.5 h-3.5" />
                              <span>Onayla</span>
                            </button>
                            <button
                              type="button"
                              onClick={() => handleDurumGuncelle(talep, 'Reddedildi')}
                              className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-red-500/15 text-red-400 border border-red-500/30 hover:bg-red-500/25"
                            >
                              <XCircle className="w-3.5 h-3.5" />
                              <span>Reddet</span>
                            </button>
                          </>
                        )}
                        {bekliyorMu && !yetkiliMi && (
                          <span className="text-xs text-slate-400">
                            Onay bekleniyor: {rolEtiketi(talep.gerekenOnayRolu)}
                          </span>
                        )}
                        {!bekliyorMu && (
                          <span className="text-xs text-slate-400">
                            {pasifDurumMetni(talep, sevkiyatiVarMi)}
                          </span>
                        )}
                      </td>
                    </tr>
                    {acikMi && (
                      <tr className="bg-[#0F172A]/70">
                        <td colSpan={10} className="px-6 py-4">
                          <p className="text-xs font-semibold text-slate-300 mb-2">Zincir İzi</p>
                          <div className="space-y-1.5">
                            {(talep.zincirIzi || []).map((adim, idx) => (
                              <div
                                key={`${talep.id}-iz-${idx}`}
                                className="flex flex-wrap items-center gap-2.5 text-xs bg-[#1E293B] border border-slate-700/70 rounded-lg px-3 py-2"
                              >
                                <span className="font-semibold text-slate-200">
                                  {rolEtiketi(adim.rol)}
                                </span>
                                <span
                                  className={`inline-flex items-center px-2 py-0.5 rounded-full text-[11px] font-semibold border ${
                                    adim.karar === 'Yetkili'
                                      ? 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30'
                                      : 'bg-slate-700/60 text-slate-300 border-slate-600'
                                  }`}
                                >
                                  {adim.karar}
                                </span>
                                <span className="text-slate-400">{adim.gerekce}</span>
                              </div>
                            ))}
                            {(!talep.zincirIzi || talep.zincirIzi.length === 0) && (
                              <p className="text-xs text-slate-400">Zincir izi bulunamadı.</p>
                            )}
                          </div>
                        </td>
                      </tr>
                    )}
                  </React.Fragment>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
