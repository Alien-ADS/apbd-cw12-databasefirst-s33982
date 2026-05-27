using Cwiczenia12.Data;
using Cwiczenia12.DTOs;
using Cwiczenia12.DTOs.GET;
using Cwiczenia12.DTOs.POST;
using Cwiczenia12.Exceptions;
using Cwiczenia12.Models;
using Microsoft.EntityFrameworkCore;

namespace Cwiczenia12.Service;

public class DbService : IDbService {
    private readonly Cw12Context _context;

    public DbService(Cw12Context context) {
        _context = context;
    }

    public async Task<List<GetPatientDTO>> Get(string? element) {
        var response = await _context.Patients.Where(e => element == null || (e.FirstName.Contains(element) || e.LastName.Contains(element))).Select(e => new GetPatientDTO {
            Pesel = e.Pesel,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Age = e.Age,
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
                From = p.From,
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
        }).ToListAsync();

        if (response is null) {
            throw new NotFoundException();
        }

        return response;
    }

    public async Task<PostBedAssignmentResponseDTO> Post(string pesel, PostBedAssignmentDTO bedAssignment) {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try {
            var wardExists = await _context.Wards.AnyAsync(e => e.Name == bedAssignment.Ward);
            if (!wardExists) {
                throw new NotFoundException("Taki oddzial nie istnieje");
            }
            
            var bedTypeExists = await _context.BedTypes.AnyAsync(e => e.Name == bedAssignment.BedType);
            if (!bedTypeExists) {
                throw new NotFoundException("Taki typ lozka nie istnieje");
            }
            
            var bedsOnWard = await _context.Beds.Where(e => e.BedType.Name == bedAssignment.BedType && e.Room.Ward.Name == bedAssignment.Ward).ToListAsync();
            if (!bedsOnWard.Any()) {
                throw new NotFoundException("Nie ma takiego lozka na tym oddziale");
            }

            var avaiableBed = await _context.Beds.Where(b => b.BedType.Name == bedAssignment.BedType && b.Room.Ward.Name == bedAssignment.Ward).Where(b => !b.BedAssignments.Any(ba => ba.From <= (bedAssignment.To ?? new DateTime(9999, 12, 31)) && (ba.To == null || ba.To >= bedAssignment.From))).FirstOrDefaultAsync();
            if (avaiableBed == null) {
                throw new NotFoundException("Brak wolnych lozek");
            }

            var newRecord = new BedAssignment {
                PatientPesel = pesel,
                BedId = avaiableBed.Id,
                From = bedAssignment.From,
                To = bedAssignment.To
            };
            
            _context.BedAssignments.Add(newRecord);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return new PostBedAssignmentResponseDTO {
                PatientPesel = pesel,
                BedType = bedAssignment.BedType,
                Ward = bedAssignment.Ward,
                From = bedAssignment.From,
                To = bedAssignment.To
            };
        }
        catch (Exception ex) {
            await transaction.RollbackAsync();
            throw;
        }

        throw new NotImplementedException();
    }
}