using Cwiczenia12.Data;
using Cwiczenia12.DTOs;
using Cwiczenia12.DTOs.GET;

namespace Cwiczenia12.Service;

public class DbService : IDbService {
    private readonly Cw12Context _context;

    public DbService(Cw12Context context) {
        _context = context;
    }
    
    public async Task<GetPatientDTO> Get(string element) {
        var response = await _context.Patients.Select(e => new GetPatientDTO {
            Pesel = e.Pesel,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Age =  e.Age,
            Sex = e.Sex ? "Male" : "Female",
            Admissions = e.Admissions.Where(p => p.PatientPesel == e.Pesel).Select(p => new GetAdmissionDTO {
                Id = p.Id,
                AdmissionDate = p.AdmissionDate,
                DischargeDate = p.DischargeDate,
                Ward = new GetWardDTO {
                    Id = p.Ward.Id,
                    Name = p.Ward.Name,
                    Description = p.Ward.Description
                }
            }).ToList(),
            BedAssignments = e.BedAssignments.Where(p => p.PatientPesel == e.Pesel).Select(p => new GetBedAssignmentDTO {
                Id = p.Id,
                From =  p.From,
                To = p.To,
                Bed = new GetBedDTO {
                    Id = p.Bed.Id,
                    BedType = new GetBedTypeDTO {
                        Id = p.Bed.BedType.Id,
                        Name = p.Bed.BedType.Name,
                        Description = p.Bed.BedType.Description
                    },
                    Room = new GetRoomDTO {
                        Id = p.Bed.Room.Id,
                        HasTv = p.Bed.Room.HasTv,
                        Ward = new GetWardDTO {
                            Id = p.Bed.Room.Ward.Id,
                            Name = p.Bed.Room.Ward.Name,
                            Description = p.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()
        });
        
        return response;
    }
}