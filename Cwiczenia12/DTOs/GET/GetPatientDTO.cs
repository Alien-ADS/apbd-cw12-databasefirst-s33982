namespace Cwiczenia12.DTOs.GET;

public class GetPatientDTO {
    public string Pesel { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Sex  { get; set; }
    public List<GetAdmissionDTO> Admissions { get; set; }
    public List<GetBedAssignmentDTO> BedAssignments { get; set; }
}