namespace Cwiczenia12.DTOs.POST;

public class PostBedAssignmentDTO {
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public string BedType { get; set; }
    public string Ward { get; set; }
}