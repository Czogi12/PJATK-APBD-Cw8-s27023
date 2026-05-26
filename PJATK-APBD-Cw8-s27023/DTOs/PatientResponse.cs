namespace PJATK_APBD_Cw8_s27023.DTOs;

public record PatientResponse(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    bool Sex
);
