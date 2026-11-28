using System.Text;
using MisionMarte.Dominio.Terrenos;
using MisionMarte.Dominio.Vehiculos;
using MisionMarte.Excepciones;

namespace MisionMarte.Dominio;

public class Marte
{
    private readonly Dictionary<Coordenada, Casilla> casillas = new();
    private readonly int ancho;
    private readonly int alto;

    public Marte(params string[] mapa)
    {
        if (mapa.Length == 0) throw new ArgumentException("El mapa no puede estar vacío.");
        alto = mapa.Length;
        ancho = mapa[0].Length;

        for (int fila = 0; fila < alto; fila++)
        {
            if (mapa[fila].Length != ancho)
                throw new ArgumentException("Todas las filas del mapa deben tener el mismo largo.");

            int y = alto - 1 - fila;
            for (int x = 0; x < ancho; x++)
            {
                var coordenada = new Coordenada(x, y);
                casillas[coordenada] = new Casilla(coordenada, TerrenoDesde(mapa[fila][x], coordenada));
            }
        }
    }

    private static Terreno TerrenoDesde(char simbolo, Coordenada c) => simbolo switch
    {
        '.' => Terreno.PisoLimpio,
        '*' => Terreno.PisoSucio,
        '^' => Terreno.Montania,
        _ => throw new ArgumentException($"Símbolo de terreno desconocido '{simbolo}' en {c}.")
    };

    public Casilla CasillaEn(Coordenada coordenada) =>
        casillas.TryGetValue(coordenada, out var casilla)
            ? casilla
            : throw new FueraDeMarteException(coordenada);

    public string Dibujar(params Vehiculo[] vehiculos)
    {
        var sb = new StringBuilder();
        for (int y = alto - 1; y >= 0; y--)
        {
            sb.Append($"{y,2} ");
            for (int x = 0; x < ancho; x++)
            {
                var c = new Coordenada(x, y);
                var vehiculo = vehiculos.FirstOrDefault(v => v.EstaEn(c));
                sb.Append(vehiculo?.Simbolo ?? casillas[c].Simbolo).Append(' ');
            }
            sb.AppendLine();
        }
        sb.Append("   ");
        for (int x = 0; x < ancho; x++) sb.Append(x % 10).Append(' ');
        return sb.ToString();
    }
}