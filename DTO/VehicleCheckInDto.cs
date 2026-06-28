using System.ComponentModel.DataAnnotations;

public class VehicleCheckInDto{
    [Required]
    [StringLength(20, MinimumLength = 2)]
    public string PlateNumber {get;set;}

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string OwnerName {get;set;}

    [Required]
    [EnumDataType(typeof(VehicleType))]
    public VehicleType VehicleType {get;set;}

    [Required]
    [EnumDataType(typeof(FeeType))]
    public FeeType FeeType {get;set;}

}