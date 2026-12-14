using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Ressenya
{
    [Key]
    public int IdRessenya { get; set; }

    public int LlocId { get; set; }
    public virtual LlocPublic Lloc { get; set; }

    public int UsuariId { get; set; }
    public virtual Usuari Usuari { get; set; }

    [Range(1,5)]
    public int Neteja { get; set; }
    [Range(1,5)]
    public int Olor { get; set; }
    [Range(1,5)]
    public int Privacitat { get; set; }

    [StringLength(500)]
    public string Comentari { get; set; }

    public DateTime Data { get; set; }
}