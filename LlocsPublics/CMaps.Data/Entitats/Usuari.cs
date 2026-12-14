using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Usuari
{
    [Key]
    public int IdUsuari { get; set; }

    [Required, StringLength(30, MinimumLength = 3)]
    public string NomUsuari { get; set; } = null!;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = null!;
    
    public DateTime DataRegistre { get; set; }
    
    [DefaultValue(0)]
    public int Karma { get; set; }
    
    public virtual ICollection<LlocPublic> Llocs { get; set; }
    public virtual ICollection<Ressenya> Ressenyes { get; set; }

    public Usuari()
    {
        Llocs = new HashSet<LlocPublic>();
        Ressenyes = new HashSet<Ressenya>();
    }
}