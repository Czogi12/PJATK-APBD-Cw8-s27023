using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s27023.Data;
using PJATK_APBD_Cw8_s27023.DTOs;
using PJATK_APBD_Cw8_s27023.Exceptions;
using PJATK_APBD_Cw8_s27023.Models;

namespace PJATK_APBD_Cw8_s27023.Services;

public class PatientService(HospitalContext context) : IPatientService
{
    public async Task<IEnumerable<Patient>> FindPatients(string? search)
    {
        var query = context.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, pattern) ||
                EF.Functions.Like(p.LastName, pattern));
        }

        return await query.ToListAsync();
    }

    public async Task AssignBed(string pesel, BedAssignmentRequest request)
    {
        if (request.To.HasValue && request.To.Value <= request.From)
            throw new InvalidDateRangeException();

        var patient = await context.Patients
            .FirstOrDefaultAsync(p => p.Pesel == pesel);
        if (patient is null)
            throw new PatientNotFoundException(pesel);

        var ward = await context.Wards
            .FirstOrDefaultAsync(w => w.Name == request.Ward);
        if (ward is null)
            throw new WardNotFoundException(request.Ward);

        var bedType = await context.BedTypes
            .FirstOrDefaultAsync(bt => bt.Name == request.BedType);
        if (bedType is null)
            throw new BedTypeNotFoundException(request.BedType);

        var candidateBedIds = await context.Beds
            .Where(b => b.BedTypeId == bedType.Id && b.Room.WardId == ward.Id)
            .Select(b => b.Id)
            .ToListAsync();

        if (candidateBedIds.Count == 0)
            throw new NoBedAvailableException(request.Ward, request.BedType);

        var occupiedBedIds = await context.BedAssignments
            .Where(ba => candidateBedIds.Contains(ba.BedId)
                         && (request.To == null || ba.From < request.To)
                         && (ba.To == null || ba.To > request.From))
            .Select(ba => ba.BedId)
            .Distinct()
            .ToListAsync();

        var freeBedId = candidateBedIds
            .Except(occupiedBedIds)
            .Cast<int?>()
            .FirstOrDefault();

        if (freeBedId is null)
            throw new NoBedAvailableException(request.Ward, request.BedType);

        var newId = await context.BedAssignments.CountAsync() + 1;


        context.BedAssignments.Add(new BedAssignment
        {
            Id = newId,
            PatientPesel = pesel,
            BedId = freeBedId.Value,
            From = request.From,
            To = request.To
        });
        await context.SaveChangesAsync();
    }
}