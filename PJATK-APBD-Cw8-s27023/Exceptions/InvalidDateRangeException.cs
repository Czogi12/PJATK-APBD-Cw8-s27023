namespace PJATK_APBD_Cw8_s27023.Exceptions;

public class InvalidDateRangeException : Exception
{
    public InvalidDateRangeException()
        : base("Data 'to' musi być późniejsza niż 'from'.")
    {
    }
}
