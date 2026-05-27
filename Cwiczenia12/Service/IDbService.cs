using Cwiczenia12.DTOs;
using Cwiczenia12.DTOs.GET;

namespace Cwiczenia12.Service;

public interface IDbService {
    Task<GetPatientDTO> Get(string element);
}