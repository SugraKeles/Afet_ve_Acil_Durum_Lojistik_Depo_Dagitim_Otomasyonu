namespace AfetLojistik.BLL.Exceptions;


/// Kullanıcının rolü talep edilen onay/red kararı için yetersiz olduğunda fırlatılır.

public class YetkiYetersizException : Exception
{
    public YetkiYetersizException(string mesaj)
        : base(mesaj)
    {
    }
}
