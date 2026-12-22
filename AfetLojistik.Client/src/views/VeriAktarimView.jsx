import React, { useState } from 'react';
import { FileUp, UploadCloud, AlertTriangle } from 'lucide-react';
import { api } from '../services/api';

const ORNEK_JSON = `[
  { "depoId": 1, "malzemeId": 3, "miktar": 180, "rafKodu": "AFD-01", "sonKullanmaTarihi": "2027-10-01" },
  { "depoId": 2, "malzemeId": 4, "miktar": 40, "rafKodu": "AFD-04", "sonKullanmaTarihi": null }
]`;

const ORNEK_AFAD_TALEP_JSON = `[
  { "bolge": "Hatay / Defne", "malzemeId": 2, "miktar": 60, "aciliyet": "Kritik" }
]`;

const ORNEK_CSV = `DepoId,MalzemeId,Miktar,RafKodu,SonKullanmaTarihi
1,5,120,KZL-12,
2,1,60,KZL-03,2027-12-22`;

const ORNEK_BELEDIYE_TALEP_CSV = `Bolge,MalzemeId,IstenenMiktar,AciliyetSeviyesi
Gaziantep / İslahiye,4,180,Yuksek`;

const ORNEK_KIZILAY_STOK_CSV = `Depo;Barkod;Adet;Raf;SKT
Adana;8690005566003;60;KZL-03;22.12.2027
Ankara;8690004455006;100;KZL-07;
Ankara;0000000000000;25;KZL-09;01.03.2027`;

const ORNEK_KIZILAY_TALEP_CSV = `Bolge;Barkod;Adet;Oncelik
Osmaniye / Merkez;8690009900005;35;Rutin`;

function ornekGetir(kurum, veriTuru) {
  const talepMi = veriTuru === 'YardimTalepleri';

  if (kurum.includes('JSON') || kurum.includes('AFAD')) {
    return talepMi
      ? { dosyaAdi: 'afad_saha_talepleri.json', icerik: ORNEK_AFAD_TALEP_JSON }
      : { dosyaAdi: 'afad_stok_partileri.json', icerik: ORNEK_JSON };
  }

  if (kurum.includes('Kızılay') || kurum.includes('Kizilay')) {
    return talepMi
      ? { dosyaAdi: 'kizilay_saha_talepleri.csv', icerik: ORNEK_KIZILAY_TALEP_CSV }
      : { dosyaAdi: 'kizilay_stok_partileri.csv', icerik: ORNEK_KIZILAY_STOK_CSV };
  }

  return talepMi
    ? { dosyaAdi: 'belediye_saha_talepleri.csv', icerik: ORNEK_BELEDIYE_TALEP_CSV }
    : { dosyaAdi: 'belediye_stok_partileri.csv', icerik: ORNEK_CSV };
}

export default function VeriAktarimView({ onBilgiGoster }) {
  const [kurum, setKurum] = useState('AFAD (JSON)');
  const [veriTuru, setVeriTuru] = useState('StokPartileri');
  const [dosyaAdi, setDosyaAdi] = useState('afad_stok_partileri.json');
  const [icerik, setIcerik] = useState(ORNEK_JSON);
  const [sonAktarimlar, setSonAktarimlar] = useState([]);
  const [sonHatalar, setSonHatalar] = useState([]);

  const handleKurumDegisimi = (yeniKurum) => {
    setKurum(yeniKurum);
    const ornek = ornekGetir(yeniKurum, veriTuru);
    setDosyaAdi(ornek.dosyaAdi);
    setIcerik(ornek.icerik);
  };

  const handleVeriTuruDegisimi = (yeniVeriTuru) => {
    setVeriTuru(yeniVeriTuru);
    const ornek = ornekGetir(kurum, yeniVeriTuru);
    setDosyaAdi(ornek.dosyaAdi);
    setIcerik(ornek.icerik);
  };

  const handleDosyaSec = (e) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setDosyaAdi(file.name);
    const reader = new FileReader();
    reader.onload = (ev) => {
      if (typeof ev.target?.result === 'string') {
        setIcerik(ev.target.result);
      }
    };
    reader.readAsText(file);
  };

  const handleAktar = async (e) => {
    e.preventDefault();
    try {
      const sonuc = await api.importHariciVeri({
        kaynakFormat: kurum,
        veriTuru,
        icerik
      });
      const reddedilen = sonuc.reddedilenSatirSayisi ?? 0;
      const hatalar = sonuc.hatalar || [];
      setSonHatalar(hatalar);
      setSonAktarimlar((prev) => [
        {
          id: Date.now(),
          kurum: sonuc.kaynakFormat,
          veriTuru: sonuc.veriTuru,
          dosya: dosyaAdi,
          adet: sonuc.aktarilanKayitSayisi,
          reddedilen,
          durum: reddedilen > 0 ? `Kısmi (${reddedilen} satır reddedildi)` : 'Tamamı Aktarıldı'
        },
        ...prev
      ]);

      if (reddedilen > 0) {
        onBilgiGoster('Veri Aktarımı Kısmen Tamamlandı', sonuc.mesaj, 'bilgi');
      } else {
        onBilgiGoster('Veri Aktarımı Tamamlandı', sonuc.mesaj, 'basari');
      }
    } catch (err) {
      onBilgiGoster('Veri Aktarım Hatası', err.message, 'hata');
    }
  };

  const kizilayStokOrnegiMi =
    (kurum.includes('Kızılay') || kurum.includes('Kizilay')) && veriTuru === 'StokPartileri';

  return (
    <div className="space-y-6">
      <form
        onSubmit={handleAktar}
        className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5"
      >
        <h2 className="text-base font-bold text-slate-100">Dış Kurum Veri İçe Aktarımı (Adapter Deseni)</h2>
        <p className="text-xs text-slate-400 mt-0.5 mb-4">
          AFAD, Türk Kızılay ve Belediyelerden gelen farklı CSV / JSON şemalarını sistem modellerine dönüştürür.
        </p>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Kaynak Kurum & Format</label>
            <select
              value={kurum}
              onChange={(e) => handleKurumDegisimi(e.target.value)}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option>AFAD (JSON)</option>
              <option>Türk Kızılay (CSV)</option>
              <option>Belediye Lojistik (CSV)</option>
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Hedef Veri Modeli</label>
            <select
              value={veriTuru}
              onChange={(e) => handleVeriTuruDegisimi(e.target.value)}
              className="w-full bg-[#0F172A] border border-slate-700 rounded-lg px-3 py-2 text-sm text-slate-100 focus:outline-none focus:border-blue-500"
            >
              <option value="StokPartileri">Stok Partileri (List&lt;StokPartisi&gt;)</option>
              <option value="YardimTalepleri">Saha Talepleri (List&lt;YardimTalebi&gt;)</option>
            </select>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-400 mb-1">Dosya Seçimi (.csv / .json)</label>
            <label className="flex items-center gap-2 bg-[#0F172A] border border-dashed border-slate-600 hover:border-blue-500 rounded-lg px-3 py-2 text-sm text-slate-300 cursor-pointer transition-colors">
              <UploadCloud className="w-4 h-4 text-blue-400 shrink-0" />
              <span className="truncate">{dosyaAdi}</span>
              <input
                type="file"
                accept=".csv,.json"
                className="hidden"
                onChange={handleDosyaSec}
              />
            </label>
          </div>
        </div>

        <div className="mt-4">
          <label className="block text-xs font-semibold text-slate-400 mb-1">
            Kaynak Veri İçeriği (JSON / CSV Önizleme)
          </label>
          <textarea
            rows={4}
            value={icerik}
            onChange={(e) => setIcerik(e.target.value)}
            className="w-full bg-[#0F172A] border border-slate-700 rounded-lg p-3 font-mono text-xs text-slate-200 focus:outline-none focus:border-blue-500"
          />
          {kizilayStokOrnegiMi && (
            <p className="mt-1.5 text-[11px] text-slate-400">
              Örnekte son satır bilerek hatalıdır (bilinmeyen barkod).
            </p>
          )}
        </div>

        <div className="mt-4 flex justify-end">
          <button
            type="submit"
            className="inline-flex items-center gap-2 px-5 py-2.5 rounded-lg text-sm font-semibold bg-emerald-600 hover:bg-emerald-500 text-white transition-colors"
          >
            <FileUp className="w-4 h-4" />
            <span>Dönüştür ve İçe Aktar</span>
          </button>
        </div>
      </form>

      {sonHatalar.length > 0 && (
        <div className="bg-[#1E293B] border border-amber-500/40 rounded-xl p-5">
          <div className="flex items-center gap-2 mb-3">
            <AlertTriangle className="w-4 h-4 text-amber-400" />
            <h3 className="text-base font-bold text-amber-300">Reddedilen Satırlar</h3>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                  <th className="py-2.5 px-3 w-24">Satır No</th>
                  <th className="py-2.5 px-3">Ham Veri</th>
                  <th className="py-2.5 px-3">Neden</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800 text-xs">
                {sonHatalar.map((hata, idx) => (
                  <tr key={`${hata.satirNo}-${idx}`} className="hover:bg-slate-800/40">
                    <td className="py-2.5 px-3 font-mono text-amber-400">{hata.satirNo}</td>
                    <td
                      className="py-2.5 px-3 font-mono text-slate-300 max-w-xs truncate"
                      title={hata.hamVeri}
                    >
                      {hata.hamVeri}
                    </td>
                    <td className="py-2.5 px-3 text-red-300">{hata.neden}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <div className="bg-[#1E293B] border border-slate-700/70 rounded-xl p-5">
        <h3 className="text-base font-bold text-slate-100 mb-4">Gerçekleşen Aktarım Geçmişi</h3>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                <th className="py-3 px-3">Dış Kurum</th>
                <th className="py-3 px-3">Dosya</th>
                <th className="py-3 px-3">Hedef Model</th>
                <th className="py-3 px-3">Aktarılan Kayıt</th>
                <th className="py-3 px-3">Reddedilen</th>
                <th className="py-3 px-3">Durum</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {sonAktarimlar.map((kayit) => (
                <tr key={kayit.id} className="hover:bg-slate-800/50 transition-colors">
                  <td className="py-3 px-3 font-medium text-slate-100">{kayit.kurum}</td>
                  <td className="py-3 px-3 font-mono text-xs text-blue-400">{kayit.dosya}</td>
                  <td className="py-3 px-3 text-slate-300">{kayit.veriTuru}</td>
                  <td className="py-3 px-3 text-slate-200">{kayit.adet} Kayıt</td>
                  <td className="py-3 px-3 text-slate-300">{kayit.reddedilen}</td>
                  <td className="py-3 px-3">
                    <span
                      className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-semibold border ${
                        kayit.reddedilen > 0
                          ? 'bg-amber-500/15 text-amber-400 border-amber-500/30'
                          : 'bg-emerald-500/15 text-emerald-400 border-emerald-500/30'
                      }`}
                    >
                      {kayit.durum}
                    </span>
                  </td>
                </tr>
              ))}
              {sonAktarimlar.length === 0 && (
                <tr>
                  <td colSpan="6" className="py-6 text-center text-xs text-slate-400">
                    Henüz aktarım yapılmadı. Yukarıdaki örnek JSON/CSV içeriğini doğrudan veya dosya seçerek aktarabilirsiniz.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
