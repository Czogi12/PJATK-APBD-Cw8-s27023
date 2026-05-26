namespace PJATK_APBD_Cw8_s27023.Exceptions;

public class WardNotFoundException : Exception
{
    public WardNotFoundException(string ward)
        : base($"Oddział '{ward}' nie istnieje.")
    {
    }
}
