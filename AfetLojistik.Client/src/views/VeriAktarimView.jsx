import React, { useState } from 'react';
import { FileUp, UploadCloud } from 'lucide-react';
import { hariciVeriOnizlemeMock } from '../data/mockData';
import StatusBadge from '../components/StatusBadge';

export default function VeriAktarimView({ onBilgiGoster }) {
  const [kurum, setKurum] = useState('AFAD (JSON)');
  const [veriTuru, setVeriTuru] = useState('StokPartileri');
  const [dosyaAdi, setDosyaAdi] = useState('afad_stok_partileri.json');

  const handleAktar = (e) => {
    e.preventDefault();
    onBilgiGoster(
      'Dış Kurum Veri Aktarımı',
      "Adım 3: .NET API Facade endpoint'ine bağlanacak (IVeriAktarimAdapter ile CSV/JSON dönüşümü)."
    );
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
              onChange={(e) => setKurum(e.target.value)}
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
                onChange={(e) => {
                  const file = e.target.files?.[0];
                  if (file) setDosyaAdi(file.name);
                }}
              />
            </label>
          </div>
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
        <h3 className="text-base font-bold text-slate-100 mb-4">Dönüştürülen Kayıt Önizlemesi</h3>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="border-b border-slate-700 text-[11px] uppercase tracking-wider text-slate-400">
                <th className="py-3 px-3">Dış Kurum</th>
                <th className="py-3 px-3">Referans Kodu</th>
                <th className="py-3 px-3">Eşleşen Malzeme</th>
                <th className="py-3 px-3">Kategori</th>
                <th className="py-3 px-3">Miktar</th>
                <th className="py-3 px-3">SKT</th>
                <th className="py-3 px-3">Durum</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-800 text-sm">
              {hariciVeriOnizlemeMock.map((kayit) => (
                <tr key={kayit.referansKod} className="hover:bg-slate-800/50 transition-colors">
                  <td className="py-3 px-3 font-medium text-slate-100">{kayit.kurum}</td>
                  <td className="py-3 px-3 font-mono text-xs text-blue-400">{kayit.referansKod}</td>
                  <td className="py-3 px-3 text-slate-200">{kayit.malzeme}</td>
                  <td className="py-3 px-3 text-slate-300">{kayit.kategori}</td>
                  <td className="py-3 px-3 text-slate-200">{kayit.miktar}</td>
                  <td className="py-3 px-3 text-slate-400">{kayit.skt}</td>
                  <td className="py-3 px-3">
                    <StatusBadge label={kayit.uyum} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
