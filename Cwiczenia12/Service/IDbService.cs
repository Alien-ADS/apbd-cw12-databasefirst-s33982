using Cwiczenia12.DTOs;
using Cwiczenia12.DTOs.GET;
using Cwiczenia12.DTOs.POST;

namespace Cwiczenia12.Service;

public interface IDbService {
    Task<List<GetPatientDTO>> Get(string element);
    Task<PostBedAssignmentResponseDTO> Post(string pesel, PostBedAssignmentDTO bedAssignment);
}