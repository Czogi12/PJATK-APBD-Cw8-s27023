namespace PJATK_APBD_Cw8_s27023.Exceptions;

public class BedTypeNotFoundException : Exception
{
    public BedTypeNotFoundException(string bedType)
        : base($"Typ łóżka '{bedType}' nie istnieje.")
    {
    }
}
