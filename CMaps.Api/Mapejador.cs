using CMaps.Api.Dtos;
using CMaps.Data.Entitats;

namespace CMaps.Api;

public static class Mapejador
{
    public static UsuariDTO AUsuari(Usuari u)
    {
        return new UsuariDTO(
            u.IdUsuari,
            u.NomUsuari,
            u.Karma
        );
    }
    
    public static LlocResumDTO ALlocResum(LlocPublic l)
    {
        return new LlocResumDTO(
            l.LlocId,
            l.Nom,
            l.Latitud,
            l.Longitud,
            l.Tipus,
            l.EsGratuit,
            l.Accessible,
            null,
            l.Ressenyes.Count
        );
    }
    
    public static LlocDetallDTO ALlocDetall(LlocPublic l)
    {
        return new LlocDetallDTO(
            l.LlocId,
            l.Nom,
            l.Latitud,
            l.Longitud,
            l.Tipus,
            l.EsGratuit,
            l.Accessible,
            null,
            l.Ressenyes.Count,
            null
        );
    }
    
    public static RessenyaDTO ARessenya(Ressenya r)
    {
        return new RessenyaDTO(
            r.IdRessenya,
            r.Neteja,
            r.Olor,
            r.Privacitat,
            r.Comentari,
            r.Data,
            r.UsuariId,
            r.Usuari.NomUsuari,
            new List<int>(),
            0,
            0,
            null
        );
    }
}