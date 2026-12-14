using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CMaps.Data.Entitats;

public class Zona
{
    [Key]
    [JsonPropertyName("id")]
    public int IdZona { get; set; }

    [Required, MaxLength(80)]
    public string Nom { get; set; } = null!;

    public TipusZona Tipus { get; set; }

    public int? IdZonaPare { get; set; }
    
    [JsonIgnore]
    public virtual Zona ZonaPare { get; set; }

    public virtual ICollection<Zona> Subzones { get; set; }
    
    [JsonIgnore]
    public virtual ICollection<LlocPublic> Llocs { get; set; }

    public Zona()
    {
        Subzones = new HashSet<Zona>();
        Llocs = new HashSet<LlocPublic>();
    }

}