using System.ComponentModel.DataAnnotations;

namespace Time2Pay.API.Options;

public class CorsOptions
{
    public const string SectionName = "Cors";
    public const string PolicyName = "Cors";

    [Required] public string[] AllowedOrigins { get; set; }
}
