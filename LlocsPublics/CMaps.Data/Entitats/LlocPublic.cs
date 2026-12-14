using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMaps.Data.Entitats;

public class LlocPublic
{
    [Key]
    public int LlocId { get; set; }

    [Required, StringLength(80, MinimumLength = 3)]
    public string Nom { get; set; } = null!;

    [StringLength(200)]
    public string Adreca { get; set; } = null!;

    public TipusLloc Tipus { get; set; }

    public bool EsGratuit { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Preu { get; set; }

    public bool Accessible { get; set; }

    public bool TeCanviador { get; set; }

    public bool Unisex { get; set; }

    [StringLength(50)]
    public string Horari { get; set; } = null!;

    [DefaultValue(Estat.ACTIU)]
    public Estat Estat { get; set; }

    public DateTime DataAlta { get; set; }
    
    public double Latitud { get; set; }
    public double Longitud { get; set; }

    public int ZonaId { get; set; }
    public virtual Zona Zona { get; set; }

    public int IdCreador { get; set; }

    [ForeignKey(nameof(IdCreador))]
    public virtual Usuari Usuari { get; set; }

    public virtual ICollection<Ressenya> Ressenyes { get; set; }

    public LlocPublic()
    {
        Ressenyes = new HashSet<Ressenya>();
    }
    
}