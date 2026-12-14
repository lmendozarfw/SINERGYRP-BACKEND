namespace SinergyRP.Application.Administrativo.Tesoreria.Dtos;

public sealed record BanxicoTipoCambioDto(decimal Valor, DateOnly Fecha);

public sealed record BanxicoBmxRespuesta(
    BanxicoBmx Bmx
);

public sealed record BanxicoBmx(
    List<BanxicoBmxSerie> Series
);

public sealed record BanxicoBmxSerie(
    string IdSerie,
    string Titulo,
    List<BanxicoBmxSerieDato> Datos
);

public sealed record BanxicoBmxSerieDato(
    string Fecha,
    string Dato
);