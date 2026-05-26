namespace PJATK_APBD_Cw8_s27023.DTOs;

public record BedAssignmentRequest(
    DateTime From,
    DateTime? To,
    string BedType,
    string Ward
);
