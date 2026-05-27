namespace Cwiczenia12.DTOs.GET;

public class GetBedAssignmentDTO {
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public GetBedDTO Bed { get; set; }
}