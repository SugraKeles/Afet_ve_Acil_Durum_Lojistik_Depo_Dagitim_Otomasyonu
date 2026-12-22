import React, { useEffect, useRef, useState } from 'react';
import { Truck, PlayCircle, CheckCheck, Snowflake, RefreshCw } from 'lucide-react';
import { api } from '../services/api';
import StatusBadge from '../components/StatusBadge';
import { durumEtiketi, rolEtiketi } from '../utils/etiketler';

export default function SevkiyatView({ onBilgiGoster, kullanici }) {
  const rolId = kullanici?.rolId;
  const sevkiyatOlusturabilir = ['Operator', 'DepoMuduru', 'AfetKoordinatoru'].includes(rolId);
  const yolaCikarabilir = ['Operator', 'DepoMuduru', 'AfetKoordinatoru'].includes(rolId);
  const teslimEdebilir = ['SahaSorumlusu', 'AfetKoordinatoru'].includes(rolId);

  const formRef = useRef(null);
  const [sevkiyatlar, setSevkiyatlar] = useState([]);
  const [talepler, setTalepler] = useState([]);
  const [depolar, setDepolar] = useState([]);
  const [stoklar, setStoklar] = useState([]);
  const [form, setForm] = useState({
    talepId: '',
    depoId: '',
    aracTipi: 'Tır',
    aracPlaka: '06 AFD 402',
    aracKapasiteM3: 85,
    sogukZincirGerekli: false
  });

  const depoStoguHesapla = (stokListesi, talep, depoId) => {
    if (!talep) return 0;
    return stokListesi
      .filter((s) => s.malzemeId === talep.malzemeId && s.depoId === Number(depoId) && s.miktar > 0
        && (!s.sonKullanmaTarihi || s.sonKullanmaTarihi.slice(0, 10) > new Date().toLocaleDateString('sv-SE')))
      .reduce((toplam, s) => toplam + s.miktar, 0);
  };

  const depoStogu = (talep, depoId) => depoStoguHesapla(stoklar, talep, depoId);

  const yeterliMi = (talep, depoId) =>
    Boolean(talep) && depoStogu(talep, depoId) >= talep.istenenMiktar;

  const uygunDepoSec = (stokListesi, depoListesi, talep, mevcutDepoId) => {
    const mevcutGecerli = depoListesi.some((d) => d.id === Number(mevcutDepoId));
    if (!talep) {
      return mevcutGecerli ? mevcutDepoId : (depoListesi[0]?.id ?? '');
    }

    if (mevcutGecerli && depoStoguHesapla(stokListesi, talep, mevcutDepoId) >= talep.istenenMiktar) {
      return mevcutDepoId;
    }

    const ilkYeterli = depoListesi.find(
      (d) => depoStoguHesapla(stokListesi, talep, d.id) >= talep.istenenMiktar
    );
    if (ilkYeterli) {
      return ilkYeterli.id;
    }

    return mevcutGecerli ? mevcutDepoId : (depoListesi[0]?.id ?? '');
  };

  const verileriYukle = async (secimiSifirla = false) => {
    try {
      const [sevkiyatList, talepList, dashboardVeri, stokList] = await Promise.all([
        api.getSevkiyatlar(),
        api.getTalepler(),
        api.getDashboard(),
        api.getStok()
      ]);
      const guvenliSevkiyatlar = sevkiyatList || [];
      const guvenliTalepler = talepList || [];
      const guvenliDepolar = dashboardVeri?.depolar || [];
      const guvenliStoklar = stokList || [];

      setSevkiyatlar(guvenliSevkiyatlar);
      setTalepler(guvenliTalepler);
      setDepolar(guvenliDepolar);
      setStoklar(guvenliStoklar);

      const uygunlar = guvenliTalepler.filter(
        (t) =>
          t.onayDurumu === 'Onaylandi' &&
          !guvenliSevkiyatlar.some((s) => s.talepId === t.id)
      );

      setForm((prev) => {
        const talepGecerli = !secimiSifirla && uygunlar.some((t) => t.id === Number(prev.talepId));
        const secilecekTalepId = talepGecerli ? prev.talepId : (uygunlar[0]?.id ?? '');
        const secilecekTalep = uygunlar.find((t) => t.id === Number(secilecekTalepId));
        return {
          ...prev,
          talepId: secilecekTalepId,
          depoId: uygunDepoSec(guvenliStoklar, guvenliDepolar, secilecekTalep, prev.depoId)
        };
      });
    } catch (err) {
      onBilgiGoster('Sevkiyat Verisi Alınamadı', err.message, 'hata');
    }
  };

  useEffect(() => {
    verileriYukle();
    const handleFocus = () => verileriYukle();
    window.addEventListener('focus', handleFocus);
    return () => window.removeEventListener('focus', handleFocus);
  }, []);

  const uygunTalepler = talepler.filter(
    (t) =>
      t.onayDurumu === 'Onaylandi' &&
      !sevkiyatlar.some((s) => s.talepId === t.id)
  );

  const seciliTalep = uygunTalepler.find((t) => t.id === Number(form.talepId));
  const seciliTalepYeterliDepolar = seciliTalep
    ? depolar.filter((d) => yeterliMi(seciliTalep, d.id))
    : [];
  const seciliDepoYeterliMi = seciliTalep ? yeterliMi(seciliTalep, form.depoId) : false;
  const olusturmaDevreDisi =
    uygunTalepler.length === 0 || !seciliTalep || !seciliDepoYeterliMi;

  const handleOlustur = async (e) => {
    e.preventDefault();
    if (uygunTalepler.length === 0) return;
    if (!seciliTalep || !yeterliMi(seciliTalep, form.depoId)) {
      onBilgiGoster('Yetersiz Stok', 'Seçili depoda yeterli stok yok.', 'hata');
      return;
    }

    try {
      const paket = await api.createSevkiyat({
        talepId: Number(form.talepId),
        depoId: Number(form.depoId),
        aracPlaka: form.aracPlaka,
        aracTipi: form.aracTipi,
        aracKapasiteM3: Number(form.aracKapasiteM3),
        sogukZincirGerekli: form.sogukZincirGerekli
      });
      await verileriYukle(true);
      onBilgiGoster(
        'Sevkiyat Paketi Oluşturuldu',
        `SVK-${paket.sevkiyat?.id} (${paket.hedefBolge}) için stok düşüldü ve manifesto hazırlandı.`,
        'basari'
      );
    } catch (err) {
      onBilgiGoster('Sevkiyat Oluşturulamadı', err.message, 'hata');
    }
  };

  const handleDurumGecisi = async (svk, hedefDurum) => {
    try {
      const guncel = await api.updateSevkiyatDurum(svk.id, hedefDurum);
      await verileriYukle();
      onBilgiGoster(
        `Durum Güncellendi (${guncel.sevkiyatKodu})`,
        `Sevkiyat yeni durumu: ${durumEtiketi(guncel.durum)}`,
        'basari'
      );
    } catch (err) {
      onBilgiGoster(`Geçiş Engellendi (${svk.sevkiyatKodu})`, err.message, 'hata');
    }
  };

  return (
    <div className="space-y-6">
      {/* Sevkiyata Hazır Onaylı Talepler Kuyruğu */}
      <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <div className="flex items-center gap-2.5">
            <h2 className="text-base font-bold text-slate-100">Sevkiyata Hazır Onaylı Talepler</h2>
            <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold border bg-blue-500/15 text-blue-400 border-blue-500/30">
              {uygunTalepler.length}
            </span>
          </div>
          <button
            type="button"
            onClick={() => verileriYukle()}
            className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-semibold bg-[#0F172A] hover:bg-slate-800 text-slate-200 border border-slate-700 transition-colors"
          >
            <RefreshCw className="w-3.5 h-3.5" />
            <span>Yenile</span>
          </button>
        </div>

        {uygunTalepler.length === 0 ? (
          <p className="text-sm text-slate-400 py-4 text-center">
            Şu an sevkiyata hazır onaylı talep yok. Onaylanan talepler burada listelenir.
          </p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                  <th className="py-3 px-3">Talep No</th>
                  <th className="py-3 px-3">Bölge</th>
                  <th className="py-3 px-3">Malzeme</th>
                  <th className="py-3 px-3">Miktar</th>
                  <th className="py-3 px-3">Aciliyet</th>
                  <th className="py-3 px-3">Uygun Depo</th>
                  <th className="py-3 px-3">Onaylayan</th>
                  <th className="py-3 px-3 text-right">İşlem</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800 text-sm">
                {uygunTalepler.map((t) => {
                  const seciliMi = Number(form.talepId) === t.id;
                  const uygunDepoAdlari = depolar
                    .filter((d) => yeterliMi(t, d.id))
                    .map((d) => d.depoAdi);
                  const uygunDepoMetni =
                    uygunDepoAdlari.length <= 2
                      ? uygunDepoAdlari.join(', ')
                      : `${uygunDepoAdlari.slice(0, 2).join(', ')} +${uygunDepoAdlari.length - 2}`;

                  return (
                    <tr
                      key={t.id}
                      className={`transition-colors ${
                        seciliMi ? 'bg-blue-500/10' : 'hover:bg-slate-800/50'
                      }`}
                    >
                      <td className="py-3 px-3 font-mono text-xs text-blue-400">{t.talepKodu}</td>
                      <td className="py-3 px-3 font-medium text-slate-100">{t.talepEdenBolge}</td>
                      <td className="py-3 px-3 text-slate-300">{t.malzemeAdi}</td>
                      <td className="py-3 px-3 font-semibold text-slate-100">{t.istenenMiktar} Koli</td>
                      <td className="py-3 px-3">
                        <StatusBadge label={t.aciliyetSeviyesi} />
                      </td>
                      <td className="py-3 px-3 text-xs text-slate-300">
                        {uygunDepoAdlari.length === 0 ? (
                          <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold border bg-red-500/15 text-red-400 border-red-500/30">
                            Stok yetersiz
                          </span>
                        ) : (
                          <span>{uygunDepoMetni}</span>
                        )}
                      </td>
                      <td className="py-3 px-3 text-xs text-slate-300">
                        <p className="font-medium text-slate-200">{t.onaylayanKullanici}</p>
                        <p className="text-[11px] text-slate-400">{rolEtiketi(t.onaylayanRol)}</p>
                      </td>
                      <td className="py-3 px-3 text-right whitespace-nowrap">
                        {sevkiyatOlusturabilir ? (
                          <button
                            type="button"
                            onClick={() => {
                              setForm((prev) => ({
                                ...prev,
                                talepId: t.id,
                                depoId: uygunDepoSec(stoklar, depolar, t, prev.depoId)
                              }));
                              formRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' });
                            }}
                            className="inline-flex items-center gap-1.5 px-3 py-1 rounded-md text-xs font-semibold bg-blue-600/20 text-blue-300 border border-blue-500/35 hover:bg-blue-600/30 transition-colors"
                          >
                            <Truck className="w-3.5 h-3.5" />
                            <span>Sevkiyat Planla</span>
                          </button>
                        ) : (
                          <span className="text-xs text-slate-400">—</span>
                        )}
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Sevkiyat Planlama Formu */}
      {sevkiyatOlusturabilir && (
      <form
        ref={formRef}
        onSubmit={handleOlustur}
        className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5"
      >
        <h2 className="text-base font-bold text-slate-100">Akıllı Sevkiyat & Araç Yükleme Planı</h2>
        <p className="text-xs text-slate-400 mt-0.5 mb-4">
          SevkiyatOperasyonFacade üzerinden Strategy parti seçimi, Builder manifesto inşası ve Observer bildirimi
        </p>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Talep Seçimi</label>
            <select
              value={form.talepId}
              onChange={(e) => {
                const yeniTalepId = e.target.value ? Number(e.target.value) : '';
                const yeniTalep = uygunTalepler.find((t) => t.id === yeniTalepId);
                setForm((prev) => ({
                  ...prev,
                  talepId: yeniTalepId,
                  depoId: uygunDepoSec(stoklar, depolar, yeniTalep, prev.depoId)
                }));
              }}
              disabled={uygunTalepler.length === 0}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500 disabled:opacity-60"
            >
              {uygunTalepler.length === 0 ? (
                <option value="">Sevkiyata hazır onaylı talep yok</option>
              ) : (
                uygunTalepler.map((t) => (
                  <option key={t.id} value={t.id}>
                    {t.talepKodu} — {t.talepEdenBolge} ({t.istenenMiktar} Koli)
                  </option>
                ))
              )}
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Çıkış Deposu</label>
            <select
              value={form.depoId}
              onChange={(e) => setForm({ ...form, depoId: Number(e.target.value) })}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              {depolar.map((d) => {
                if (!seciliTalep) {
                  return <option key={d.id} value={d.id}>{d.depoAdi}</option>;
                }
                const stok = depoStogu(seciliTalep, d.id);
                const yeterli = stok >= seciliTalep.istenenMiktar;
                return (
                  <option key={d.id} value={d.id} disabled={!yeterli}>
                    {d.depoAdi} — {stok} koli{yeterli ? '' : ' (yetersiz)'}
                  </option>
                );
              })}
            </select>
            {seciliTalep && (
              seciliTalepYeterliDepolar.length === 0 ? (
                <p className="mt-1.5 text-xs font-medium text-red-400">
                  Hiçbir depoda bu talep için yeterli stok yok (gereken {seciliTalep.istenenMiktar} koli).
                </p>
              ) : (
                <p className="mt-1.5 text-[11px] text-slate-400">
                  Depo stokları: {depolar.map((d) => `${d.depoAdi}: ${depoStogu(seciliTalep, d.id)}`).join(', ')}
                </p>
              )
            )}
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Hedef Afet Bölgesi</label>
            <input
              type="text"
              readOnly
              value={seciliTalep?.talepEdenBolge || '—'}
              className="w-full bg-[#0F172A]/70 border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-300"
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
                value={form.aracPlaka}
                onChange={(e) => setForm({ ...form, aracPlaka: e.target.value })}
                className="w-3/5 bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
              <input
                type="number"
                min="1"
                max="150"
                value={form.aracKapasiteM3}
                onChange={(e) => setForm({ ...form, aracKapasiteM3: Number(e.target.value) })}
                className="w-2/5 bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
              />
            </div>
          </div>

          <div className="flex items-end pb-1">
            <label className="inline-flex items-center gap-2.5 cursor-pointer select-none px-3 py-2 rounded-lg bg-[#0F172A] border border-slate-700 w-full">
              <input
                type="checkbox"
                checked={form.sogukZincirGerekli}
                onChange={(e) => setForm({ ...form, sogukZincirGerekli: e.target.checked })}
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
            disabled={olusturmaDevreDisi}
            className={`inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-semibold bg-blue-600 text-white transition-colors ${
              olusturmaDevreDisi ? 'opacity-50 cursor-not-allowed' : 'hover:bg-blue-500'
            }`}
          >
            <Truck className="w-4 h-4" />
            <span>Sevkiyat Paketi Oluştur</span>
          </button>
        </div>
      </form>
      )}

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
                <th className="py-3 px-3">Tarih</th>
                <th className="py-3 px-3">Durum</th>
                <th className="py-3 px-3 text-right">Durum Geçişi</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {sevkiyatlar.map((svk) => {
                const yolaCikarGoster = svk.durum === 'Hazirlaniyor' && yolaCikarabilir;
                const teslimEdildiGoster = svk.durum === 'Yolda' && teslimEdebilir;

                return (
                <tr key={svk.id} className="hover:bg-slate-800/50 transition-colors">
                  <td className="py-3 px-3">
                    <p className="font-mono text-xs text-blue-400">{svk.sevkiyatKodu}</p>
                    <p className="text-[11px] text-slate-400">{svk.talepKodu}</p>
                  </td>
                  <td className="py-3 px-3 font-medium text-slate-100">{svk.hedefBolge}</td>
                  <td className="py-3 px-3 text-slate-300">
                    <span>{svk.aracTipi}</span>
                    <span className="ml-2 font-mono text-xs text-slate-400">({svk.aracPlaka})</span>
                  </td>
                  <td className="py-3 px-3 text-slate-300">{svk.olusturmaTarihi?.slice(0, 10)}</td>
                  <td className="py-3 px-3">
                    <StatusBadge label={svk.durum} />
                  </td>
                  <td className="py-3 px-3 text-right space-x-2 whitespace-nowrap">
                    {yolaCikarGoster && (
                      <button
                        type="button"
                        onClick={() => handleDurumGecisi(svk, 'Yolda')}
                        className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-orange-500/15 text-orange-400 border border-orange-500/30 hover:bg-orange-500/25"
                      >
                        <PlayCircle className="w-3.5 h-3.5" />
                        <span>Yola Çıkar</span>
                      </button>
                    )}
                    {teslimEdildiGoster && (
                      <button
                        type="button"
                        onClick={() => handleDurumGecisi(svk, 'TeslimEdildi')}
                        className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md text-xs font-semibold bg-emerald-500/15 text-emerald-400 border border-emerald-500/30 hover:bg-emerald-500/25"
                      >
                        <CheckCheck className="w-3.5 h-3.5" />
                        <span>Teslim Edildi</span>
                      </button>
                    )}
                    {svk.durum === 'TeslimEdildi' && (
                      <span className="text-xs text-slate-400">Tamamlandı</span>
                    )}
                    {!yolaCikarGoster && !teslimEdildiGoster && svk.durum !== 'TeslimEdildi' && (
                      <span className="text-xs text-slate-400">—</span>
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
