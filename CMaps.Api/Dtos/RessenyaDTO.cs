namespace CMaps.Api.Dtos;

public record RessenyaDTO(
    int Id,
    int Neteja,
    int Olor,
    int Privacitat,
    string? Comentari,
    DateTime Data,
    int IdUsuari,
    string NomUsuari,
    List<int> Etiquetes,
    int VotsUtil,
    int VotsNoUtil,
    bool? ElMeuVot
);