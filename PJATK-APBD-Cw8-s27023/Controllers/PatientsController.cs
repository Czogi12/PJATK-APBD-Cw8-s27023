using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw8_s27023.DTOs;
using PJATK_APBD_Cw8_s27023.Exceptions;
using PJATK_APBD_Cw8_s27023.Services;

namespace PJATK_APBD_Cw8_s27023.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var patients = await patientService.FindPatients(search);

        var result = patients.Select(p => new PatientResponse(
            p.Pesel,
            p.FirstName,
            p.LastName,
            p.Age,
            p.Sex
        ));

        return Ok(result);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(string pesel, [FromBody] BedAssignmentRequest request)
    {
        try
        {
            await patientService.AssignBed(pesel, request);
            return Created();
        }
        catch (InvalidDateRangeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (PatientNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (WardNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (BedTypeNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (NoBedAvailableException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
