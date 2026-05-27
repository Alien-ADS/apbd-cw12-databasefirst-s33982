namespace Cwiczenia12.DTOs.GET;

public class GetAdmissionDTO {
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public GetWardDTO Ward { get; set; }
}