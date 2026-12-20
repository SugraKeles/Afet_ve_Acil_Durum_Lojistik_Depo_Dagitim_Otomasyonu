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

export const ROL_SIRASI = {
  SahaSorumlusu: 1,
  DepoMuduru: 2,
  AfetKoordinatoru: 3
};

export function kararVerebilirMi(rolId, gerekenRol) {
  const kullaniciSira = ROL_SIRASI[rolId] ?? 0;
  const gerekenSira = ROL_SIRASI[gerekenRol] ?? 0;
  return kullaniciSira > 0 && kullaniciSira >= gerekenSira;
}
