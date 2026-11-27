using MisionMarte.Dominio.Limpieza;
using MisionMarte.Dominio.Terrenos;

namespace MisionMarte.Dominio;


public sealed class Casilla
{
    private readonly Coordenada coordenada;
    private Terreno terreno;

    internal Casilla(Coordenada coordenada, Terreno terreno)
    {
        this.coordenada = coordenada;
        this.terreno = terreno;
    }

    public void VerificarTransitable() => terreno.VerificarTransitable(coordenada);

    /// <summary>
    /// Solo un <see cref="DispositivoDeLimpieza"/> puede pedirle a la casilla que se limpie.
    /// Como el constructor del dispositivo es interno al vehículo, nadie más puede hacerlo.
    /// </summary>
    public void SerLimpiadaPor(DispositivoDeLimpieza dispositivo)
    {
        ArgumentNullException.ThrowIfNull(dispositivo);
        terreno = terreno.Limpiado();
    }

    public char Simbolo => terreno.Simbolo;

    public override string ToString() => $"{coordenada} {terreno}";
}