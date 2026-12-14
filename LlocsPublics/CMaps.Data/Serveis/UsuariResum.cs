using CMaps.Data.Entitats;

namespace CMaps.Data.Serveis;

public record UsuariResum(
    Usuari Usuari,
    int NumRessenyes,
    int NumLlocsCreats);