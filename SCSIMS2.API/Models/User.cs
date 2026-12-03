namespace SCSIMS2.API.Models;

/// <summary>
/// API Model - IdentityUser Class Extended
/// </summary>
public class User : IdentityUser
{
    public string ImgPath { get; set; } = "/uploadedImg/default.png";
}
