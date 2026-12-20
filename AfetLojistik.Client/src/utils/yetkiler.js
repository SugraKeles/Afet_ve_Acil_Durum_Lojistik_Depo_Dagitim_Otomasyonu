export const ROL_ETIKETLERI = {
  AfetKoordinatoru: 'Afet Bölge Koordinatörü',
  DepoMuduru: 'Depo Müdürü',
  SahaSorumlusu: 'Saha Sorumlusu',
  Operator: 'Depo Operatörü'
};

export function rolEtiketi(rolId) {
  return ROL_ETIKETLERI[rolId] || rolId || '';
}

const TUM_ROLLER = ['SahaSorumlusu', 'DepoMuduru', 'AfetKoordinatoru', 'Operator'];

export const SEKME_ROLLERI = {
  dashboard: TUM_ROLLER,
  stok: ['Operator', 'DepoMuduru', 'AfetKoordinatoru'],
  talep: ['SahaSorumlusu', 'DepoMuduru', 'AfetKoordinatoru'],
  sevkiyat: TUM_ROLLER,
  veri: ['DepoMuduru', 'AfetKoordinatoru']
};

export function sekmeGorunurMu(rolId, sekme) {
  const izinliRoller = SEKME_ROLLERI[sekme];
  if (!izinliRoller || !rolId) return false;
  return izinliRoller.includes(rolId);
}
