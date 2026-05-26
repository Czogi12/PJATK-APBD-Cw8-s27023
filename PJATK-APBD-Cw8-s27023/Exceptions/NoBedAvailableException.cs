namespace PJATK_APBD_Cw8_s27023.Exceptions;

public class NoBedAvailableException : Exception
{
    public NoBedAvailableException(string ward, string bedType)
        : base($"Brak wolnego łóżka typu '{bedType}' na oddziale '{ward}' w podanym okresie.")
    {
    }
}
