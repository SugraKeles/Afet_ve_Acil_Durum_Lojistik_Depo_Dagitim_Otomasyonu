import React, { useEffect, useState } from 'react';
import { CheckCircle2, XCircle, Send } from 'lucide-react';
import { api } from '../services/api';
import StatusBadge from '../components/StatusBadge';
import { durumEtiketi, rolEtiketi } from '../utils/etiketler';

export default function TalepOnayView({ onBilgiGoster, kullanici }) {
  const talepOlusturabilir = kullanici?.rolId !== 'Operator';

  const [talepler, setTalepler] = useState([]);
  const [sevkiyatlar, setSevkiyatlar] = useState([]);
  const [malzemeler, setMalzemeler] = useState([]);
  const [aciliyetFiltre, setAciliyetFiltre] = useState('Tumu');
  const [form, setForm] = useState({
    talepEdenBolge: 'Hatay / Defne Sahra Merkezi',
    malzemeId: 6,
    istenenMiktar: 120,
    aciliyetSeviyesi: 'Kritik'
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

  const filtrelenmisTalepler = talepler.filter(
    (t) => aciliyetFiltre === 'Tumu' || t.aciliyetSeviyesi === aciliyetFiltre
  );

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
        `Talep Değerlendirildi (${olusan.talepKodu})`,
        `Onay zinciri sonucu: ${durumEtiketi(olusan.onayDurumu)} (Yetkili Makam: ${rolEtiketi(olusan.onaylayanRol)}).`,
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
      onBilgiGoster(
        `Talep Güncellendi (${guncel.talepKodu})`,
        `Durum: ${durumEtiketi(guncel.onayDurumu)} • Yetkili: ${rolEtiketi(guncel.onaylayanRol)}`,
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
          Onay hiyerarşisi: Saha Sorumlusu (0-50) → Depo Müdürü (51-250) → Afet Bölge Koordinatörü (250+ / Kritik Tıbbi)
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
              {filtrelenmisTalepler.map((talep) => {
                const sevkiyatiVarMi = sevkiyatliTalepIdleri.has(talep.id);
                const onaylaGoster =
                  talep.onayDurumu === 'Bekliyor' || talep.onayDurumu === 'UstMakamaAktarildi';
                const reddetGoster =
                  talep.onayDurumu !== 'Reddedildi' && !sevkiyatiVarMi;

                return (
                  <tr key={talep.id} className="hover:bg-slate-800/50 transition-colors">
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
                    <td className="py-3 px-3 text-xs text-slate-300">{rolEtiketi(talep.onaylayanRol)}</td>
                    <td className="py-3 px-3 text-right space-x-2 whitespace-nowrap">
                      {onaylaGoster && (
                        <button
                          type="button"
                          onClick={() => handleDurumGuncelle(talep, 'Onaylandi')}
                          className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-500/15 text-emerald-400 border border-emerald-500/30 hover:bg-emerald-500/25"
                        >
                          <CheckCircle2 className="w-3.5 h-3.5" />
                          <span>Onayla</span>
                        </button>
                      )}
                      {reddetGoster && (
                        <button
                          type="button"
                          onClick={() => handleDurumGuncelle(talep, 'Reddedildi')}
                          className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-red-500/15 text-red-400 border border-red-500/30 hover:bg-red-500/25"
                        >
                          <XCircle className="w-3.5 h-3.5" />
                          <span>Reddet</span>
                        </button>
                      )}
                      {!onaylaGoster && !reddetGoster && (
                        <span className="text-xs text-slate-400">
                          {pasifDurumMetni(talep, sevkiyatiVarMi)}
                        </span>
                      )}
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
