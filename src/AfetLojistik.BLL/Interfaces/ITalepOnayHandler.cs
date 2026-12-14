using AfetLojistik.Entities.Enums;
using AfetLojistik.Entities.Models;

namespace AfetLojistik.BLL.Interfaces;

/// <summary>
/// Chain of Responsibility Deseni: Yardım taleplerini yetki hiyerarşisine göre onaylayan zincir sözleşmesi.
/// </summary>
public interface ITalepOnayHandler
{
    ITalepOnayHandler SetNext(ITalepOnayHandler next);
    OnayDurumu Onayla(YardimTalebi talep);
}
