const DURUM_ETIKETLERI = {
  Hazirlaniyor: 'Hazırlanıyor',
  Yolda: 'Yolda',
  TeslimEdildi: 'Teslim Edildi',
  Bekliyor: 'Bekliyor',
  UstMakamaAktarildi: 'Üst Makama Aktarıldı',
  Onaylandi: 'Onaylandı',
  Reddedildi: 'Reddedildi',
  Yuksek: 'Yüksek',
  Kritik: 'Kritik',
  Normal: 'Normal'
};

const ROL_ETIKETLERI = {
  AfetKoordinatoru: 'Afet Bölge Koordinatörü',
  DepoMuduru: 'Depo Müdürü',
  SahaSorumlusu: 'Saha Sorumlusu',
  Operator: 'Depo Operatörü'
};

export function durumEtiketi(deger) {
  return DURUM_ETIKETLERI[deger] ?? deger;
}

export function rolEtiketi(deger) {
  if (!deger || deger === '-') {
    return '—';
  }
  return ROL_ETIKETLERI[deger] ?? deger;
}

const KATEGORI_ETIKETLERI = {
  Gida: 'Gıda',
  Tibbi: 'İlaç / Tıbbi',
  Barinma: 'Barınma',
  Giyim: 'Giyim / Hijyen'
};

export function kategoriEtiketi(deger) {
  if (!deger || deger === '-') {
    return '—';
  }
  return KATEGORI_ETIKETLERI[deger] ?? deger;
}
