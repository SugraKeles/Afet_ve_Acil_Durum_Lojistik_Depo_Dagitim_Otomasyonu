export const roller = [
  { id: 'AfetKoordinatoru', ad: 'Afet Bölge Koordinatörü' },
  { id: 'DepoMuduru', ad: 'Depo Müdürü' },
  { id: 'SahaSorumlusu', ad: 'Saha Sorumlusu' },
  { id: 'Operator', ad: 'Depo Operatörü' }
];

export const depolar = [
  { id: 1, ad: 'Ankara Ana Lojistik Merkezi', sehir: 'Ankara', kapasiteM3: 5000, dolulukM3: 3420 },
  { id: 2, ad: 'Adana Bölge Aktarma Deposu', sehir: 'Adana', kapasiteM3: 3500, dolulukM3: 2680 },
  { id: 3, ad: 'İstanbul Avrupa Hub', sehir: 'İstanbul', kapasiteM3: 6000, dolulukM3: 3910 }
];

export const dashboardKpis = [
  {
    id: 'toplam-stok',
    baslik: 'Toplam Stok',
    deger: '14.280 Koli',
    altBilgi: 'Depo Doluluğu: %68,4 (m³)',
    renk: 'blue'
  },
  {
    id: 'kritik-urun',
    baslik: 'Kritik Seviyedeki Ürünler',
    deger: '4 Kalem',
    altBilgi: 'Kritik eşik altında acil ikmal',
    renk: 'red'
  },
  {
    id: 'skt-yakin',
    baslik: 'SKT < 7 Gün Ürünler',
    deger: '3 Parti',
    altBilgi: 'FEFO öncelikli çıkış önerilir',
    renk: 'orange'
  },
  {
    id: 'aktif-sevkiyat',
    baslik: 'Aktif Sevkiyatlar',
    deger: '6 Araç',
    altBilgi: '4 Yolda • 2 Hazırlanıyor',
    renk: 'emerald'
  }
];

export const dashboardOzetKayitlari = [
  {
    kod: 'SVK-2041',
    malzeme: 'Acil Tıbbi Müdahale Seti',
    konum: 'Hatay / Antakya',
    miktar: '120 Koli',
    kategori: 'Tibbi',
    durum: 'Yolda'
  },
  {
    kod: 'PRT-1088',
    malzeme: 'Bebek Maması (0-6 Ay)',
    konum: 'Raf A-14 (Adana)',
    miktar: '45 Koli',
    kategori: 'Gida',
    durum: 'SKT < 4 Gün'
  },
  {
    kod: 'SVK-2042',
    malzeme: 'Kışlık Aile Çadırı (16 m²)',
    konum: 'Adıyaman / Merkez',
    miktar: '80 Adet',
    kategori: 'Barinma',
    durum: 'Hazırlanıyor'
  },
  {
    kod: 'PRT-1095',
    malzeme: 'İçme Suyu (5L x 4)',
    konum: 'Raf B-02 (Ankara)',
    miktar: '1.450 Koli',
    kategori: 'Gida',
    durum: 'Stokta Uygun'
  },
  {
    kod: 'SVK-2039',
    malzeme: 'Termal Battaniye & Uyku Tulumu',
    konum: 'Kahramanmaraş',
    miktar: '310 Koli',
    kategori: 'Giyim',
    durum: 'Teslim Edildi'
  }
];

export const canliKritikUyarilar = [
  {
    id: 1,
    seviye: 'KRİTİK',
    baslik: 'İnsülin Soğuk Zincir Kiti',
    detay: 'Mevcut: 18 Koli (Kritik Eşik: 50) • Ankara Ana Depo',
    zaman: '2 dk önce'
  },
  {
    id: 2,
    seviye: 'SKT < 4 GÜN',
    baslik: 'Bebek Maması Parti #PRT-1088',
    detay: 'Son kullanma tarihi yaklaşıyor • Raf A-14 (FEFO önceliği)',
    zaman: '8 dk önce'
  },
  {
    id: 3,
    seviye: 'KRİTİK',
    baslik: 'Steril Gazlı Bez & Travma Seti',
    detay: 'Mevcut: 25 Koli (Kritik Eşik: 100) • Adana Deposu',
    zaman: '15 dk önce'
  },
  {
    id: 4,
    seviye: 'SKT < 6 GÜN',
    baslik: 'UHT Süt 1L Parti #PRT-1042',
    detay: 'Raf C-08 • Acil saha dağıtımı planlanmalı',
    zaman: '27 dk önce'
  },
  {
    id: 5,
    seviye: 'YÜKSEK',
    baslik: 'Jeneratör Yakıt Bidonu (20L)',
    detay: 'Mevcut: 32 Adet (Kritik Eşik: 40) • İstanbul Hub',
    zaman: '41 dk önce'
  }
];

export const stokPartileriMock = [
  {
    id: 'PRT-1088',
    barkod: '8690001122001',
    malzemeAdi: 'Bebek Maması (0-6 Ay)',
    kategori: 'Gida',
    depo: 'Adana Bölge Aktarma Deposu',
    miktar: 45,
    birimHacim: 0.18,
    kritikEsik: 60,
    rafKodu: 'A-14',
    girisTarihi: '2026-11-02',
    skt: '2026-12-18'
  },
  {
    id: 'PRT-1091',
    barkod: '8690003344002',
    malzemeAdi: 'İnsülin Soğuk Zincir Kiti',
    kategori: 'Tibbi',
    depo: 'Ankara Ana Lojistik Merkezi',
    miktar: 18,
    birimHacim: 0.12,
    kritikEsik: 50,
    rafKodu: 'S-01',
    girisTarihi: '2026-11-18',
    skt: '2027-01-04'
  },
  {
    id: 'PRT-1095',
    barkod: '8690005566003',
    malzemeAdi: 'İçme Suyu (5L x 4)',
    kategori: 'Gida',
    depo: 'Ankara Ana Lojistik Merkezi',
    miktar: 1450,
    birimHacim: 0.08,
    kritikEsik: 300,
    rafKodu: 'B-02',
    girisTarihi: '2026-12-01',
    skt: '2027-11-15'
  },
  {
    id: 'PRT-1102',
    barkod: '8690007788004',
    malzemeAdi: 'Kışlık Aile Çadırı (16 m²)',
    kategori: 'Barinma',
    depo: 'Adana Bölge Aktarma Deposu',
    miktar: 210,
    birimHacim: 0.85,
    kritikEsik: 50,
    rafKodu: 'D-04',
    girisTarihi: '2026-11-24',
    skt: null
  },
  {
    id: 'PRT-1108',
    barkod: '8690009900005',
    malzemeAdi: 'Termal Battaniye (10lu Paket)',
    kategori: 'Giyim',
    depo: 'İstanbul Avrupa Hub',
    miktar: 640,
    birimHacim: 0.22,
    kritikEsik: 120,
    rafKodu: 'E-09',
    girisTarihi: '2026-12-05',
    skt: null
  }
];

export const yardimTalepleriMock = [
  {
    id: 'TLP-501',
    bolge: 'Hatay / Defne Sahra Hastanesi',
    malzeme: 'Acil Tıbbi Müdahale Seti',
    miktar: 320,
    aciliyet: 'Kritik',
    onayDurumu: 'Bekliyor',
    yetkiliMakam: 'AfetKoordinatoru',
    tarih: '2026-12-14'
  },
  {
    id: 'TLP-502',
    bolge: 'Adıyaman / Gölbaşı Çadırkent',
    malzeme: 'Kışlık Aile Çadırı (16 m²)',
    miktar: 140,
    aciliyet: 'Yuksek',
    onayDurumu: 'UstMakamaAktarildi',
    yetkiliMakam: 'DepoMuduru',
    tarih: '2026-12-14'
  },
  {
    id: 'TLP-503',
    bolge: 'Kahramanmaraş / Pazarcık',
    malzeme: 'Termal Battaniye (10lu Paket)',
    miktar: 40,
    aciliyet: 'Normal',
    onayDurumu: 'Onaylandi',
    yetkiliMakam: 'SahaSorumlusu',
    tarih: '2026-12-13'
  },
  {
    id: 'TLP-504',
    bolge: 'Malatya / Doğanşehir',
    malzeme: 'Bebek Maması (0-6 Ay)',
    miktar: 85,
    aciliyet: 'Kritik',
    onayDurumu: 'Onaylandi',
    yetkiliMakam: 'DepoMuduru',
    tarih: '2026-12-13'
  }
];

export const sevkiyatlarMock = [
  {
    id: 'SVK-2041',
    talepId: 'TLP-501',
    hedefBolge: 'Hatay / Defne Sahra Hastanesi',
    aracTipi: 'Soğuk Hava Aracı',
    plaka: '06 AFD 118',
    kapasiteM3: 45,
    sogukZincir: true,
    durum: 'Yolda',
    tarih: '2026-12-14'
  },
  {
    id: 'SVK-2042',
    talepId: 'TLP-502',
    hedefBolge: 'Adıyaman / Gölbaşı Çadırkent',
    aracTipi: 'Tır',
    plaka: '01 KZL 904',
    kapasiteM3: 90,
    sogukZincir: false,
    durum: 'Hazirlaniyor',
    tarih: '2026-12-14'
  },
  {
    id: 'SVK-2039',
    talepId: 'TLP-498',
    hedefBolge: 'Kahramanmaraş / Pazarcık',
    aracTipi: 'Kamyon',
    plaka: '34 BLD 312',
    kapasiteM3: 55,
    sogukZincir: false,
    durum: 'TeslimEdildi',
    tarih: '2026-12-13'
  },
  {
    id: 'SVK-2038',
    talepId: 'TLP-495',
    hedefBolge: 'Malatya / Doğanşehir',
    aracTipi: 'Panelvan',
    plaka: '44 AFD 077',
    kapasiteM3: 18,
    sogukZincir: false,
    durum: 'TeslimEdildi',
    tarih: '2026-12-12'
  }
];

export const hariciVeriOnizlemeMock = [
  {
    kurum: 'AFAD (JSON)',
    referansKod: 'AFD-9921',
    malzeme: 'Jeneratör (5 kVA)',
    kategori: 'Barinma',
    miktar: '24 Adet',
    skt: '-',
    uyum: 'Şema Uyumlu'
  },
  {
    kurum: 'Türk Kızılay (CSV)',
    referansKod: 'KZL-4410',
    malzeme: 'Kuru Bakliyat Kumanyası',
    kategori: 'Gida',
    miktar: '500 Koli',
    skt: '2027-09-30',
    uyum: 'Şema Uyumlu'
  },
  {
    kurum: 'Belediye Lojistik (CSV)',
    referansKod: 'BLD-1208',
    malzeme: 'Kişisel Hijyen Seti',
    kategori: 'Giyim',
    miktar: '320 Koli',
    skt: '2028-03-15',
    uyum: 'Şema Uyumlu'
  }
];
