import React, { useState } from 'react';
import { FileUp, UploadCloud } from 'lucide-react';
import { api } from '../services/api';
import StatusBadge from '../components/StatusBadge';

const ORNEK_JSON = `[
  { "depoId": 1, "malzemeId": 3, "miktar": 180, "rafKodu": "AFD-01", "sonKullanmaTarihi": "2027-10-01" },
  { "depoId": 2, "malzemeId": 4, "miktar": 40, "rafKodu": "AFD-04", "sonKullanmaTarihi": null }
]`;

const ORNEK_CSV = `DepoId,MalzemeId,Miktar,RafKodu,SonKullanmaTarihi
1,5,120,KZL-12,
2,1,60,KZL-03,2026-12-22`;

export default function VeriAktarimView({ onBilgiGoster }) {
  const [kurum, setKurum] = useState('AFAD (JSON)');
  const [veriTuru, setVeriTuru] = useState('StokPartileri');
  const [dosyaAdi, setDosyaAdi] = useState('afad_stok_partileri.json');
  const [icerik, setIcerik] = useState(ORNEK_JSON);
  const [sonAktarimlar, setSonAktarimlar] = useState([]);

  const handleKurumDegisimi = (yeniKurum) => {
    setKurum(yeniKurum);
    if (yeniKurum.includes('JSON')) {
      setDosyaAdi('afad_stok_partileri.json');
      setIcerik(ORNEK_JSON);
    } else {
      setDosyaAdi('kizilay_stok_partileri.csv');
      setIcerik(ORNEK_CSV);
    }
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
      setSonAktarimlar((prev) => [
        {
          id: Date.now(),
          kurum: sonuc.kaynakFormat,
          veriTuru: sonuc.veriTuru,
          dosya: dosyaAdi,
          adet: sonuc.aktarilanKayitSayisi,
          durum: 'Şema Uyumlu'
        },
        ...prev
      ]);
      onBilgiGoster('Veri Aktarımı Tamamlandı', sonuc.mesaj, 'basari');
    } catch (err) {
      onBilgiGoster('Veri Aktarım Hatası', err.message, 'hata');
    }
  };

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
              onChange={(e) => setVeriTuru(e.target.value)}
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
                  <td className="py-3 px-3">
                    <StatusBadge label={kayit.durum} />
                  </td>
                </tr>
              ))}
              {sonAktarimlar.length === 0 && (
                <tr>
                  <td colSpan="5" className="py-6 text-center text-xs text-slate-400">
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
