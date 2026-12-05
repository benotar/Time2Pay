using System.ComponentModel.DataAnnotations;

namespace Time2Pay.API.Options;

public class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    [Required]
    public string Authority { get; set; }

    [Required] 
    public string ClientId { get; set; }

    [Required] 
    public string Audience { get; set; }

    [Required] 
    public string Issuer { get; set; }

    [Required] 
    public string MetadataAddress { get; set; }
}
