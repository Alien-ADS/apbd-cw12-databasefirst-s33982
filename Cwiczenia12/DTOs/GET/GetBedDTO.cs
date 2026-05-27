namespace Cwiczenia12.DTOs.GET;

public class GetBedDTO {
    public int Id { get; set; }
    public GetBedTypeDTO BedType { get; set; }
    public GetRoomDTO Room { get; set; }
}