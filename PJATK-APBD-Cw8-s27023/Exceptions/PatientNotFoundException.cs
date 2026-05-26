namespace PJATK_APBD_Cw8_s27023.Exceptions;

public class PatientNotFoundException : Exception
{
    public PatientNotFoundException(string pesel)
        : base($"Pacjent o numerze PESEL '{pesel}' nie istnieje.")
    {
    }
}
