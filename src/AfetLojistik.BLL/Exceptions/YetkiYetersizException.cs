namespace AfetLojistik.BLL.Exceptions;

/// <summary>
/// Kullanıcının rolü talep edilen onay/red kararı için yetersiz olduğunda fırlatılır.
/// </summary>
public class YetkiYetersizException : Exception
{
    public YetkiYetersizException(string mesaj)
        : base(mesaj)
    {
    }
}
