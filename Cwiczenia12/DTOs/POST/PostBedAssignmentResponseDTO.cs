namespace Cwiczenia12.DTOs.POST;

public class PostBedAssignmentResponseDTO {
    public string PatientPesel { get; set; }
    public string BedType { get; set; }
    public string Ward { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
}