using PJATK_APBD_Cw8_s27023.DTOs;
using PJATK_APBD_Cw8_s27023.Models;

namespace PJATK_APBD_Cw8_s27023.Services;

public interface IPatientService
{
    Task<IEnumerable<Patient>> FindPatients(string? search);
    Task AssignBed(string pesel, BedAssignmentRequest request);
}
