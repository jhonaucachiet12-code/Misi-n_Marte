using MisionMarte.Dominio.Direcciones;
using MisionMarte.Dominio.Limpieza;
using MisionMarte.Excepciones;

namespace MisionMarte.Dominio.Vehiculos;


public abstract class Vehiculo
{
    private readonly Marte marte;
    private readonly DispositivoDeLimpieza limpieza = new();
    private Coordenada posicion;
    private Direccion direccion;

    protected Vehiculo(Marte marte, Coordenada posicionInicial, Direccion direccionInicial)
    {
        this.marte = marte ?? throw new ArgumentNullException(nameof(marte));
        direccion = direccionInicial ?? throw new ArgumentNullException(nameof(direccionInicial));

        marte.CasillaEn(posicionInicial).VerificarTransitable();
        posicion = posicionInicial;
    }

    protected abstract int CasillasPorAvance { get; }

    public abstract string Nombre { get; }
    public abstract char Simbolo { get; }

    public void GirarIzquierda() => direccion = direccion.Izquierda();

    public void GirarDerecha() => direccion = direccion.Derecha();

    public void AlternarLimpieza() => limpieza.Alternar();

    public void Avanzar()
    {
        var trayecto = CalcularTrayecto();
        foreach (var casilla in trayecto)
            casilla.VerificarTransitable();

        foreach (var casilla in trayecto)
            limpieza.ProcesarAlTransitar(casilla);

        posicion = DestinoDe(CasillasPorAvance);
    }

    private static readonly Dictionary<char, Action<Vehiculo>> Comandos = new()
    {
        ['I'] = v => v.GirarIzquierda(),
        ['D'] = v => v.GirarDerecha(),
        ['A'] = v => v.Avanzar(),
        ['L'] = v => v.AlternarLimpieza(),
    };

    public void Ejecutar(char comando) => AccionDe(comando)(this);


    public void Ejecutar(string comandos)
    {
        var acciones = comandos.Select(AccionDe).ToList();
        foreach (var accion in acciones) accion(this);
    }

    private static Action<Vehiculo> AccionDe(char comando) =>
        Comandos.TryGetValue(char.ToUpperInvariant(comando), out var accion)
            ? accion
            : throw new ComandoInvalidoException(comando);

    public bool EstaEn(Coordenada coordenada) => posicion == coordenada;

    public override string ToString() =>
        $"{Nombre} en {posicion} mirando al {direccion} [{limpieza}]";



    private List<Casilla> CalcularTrayecto()
    {
        var trayecto = new List<Casilla>();
        var actual = posicion;
        for (int i = 0; i < CasillasPorAvance; i++)
        {
            actual = direccion.Siguiente(actual);
            trayecto.Add(marte.CasillaEn(actual));
        }
        return trayecto;
    }

    private Coordenada DestinoDe(int pasos)
    {
        var destino = posicion;
        for (int i = 0; i < pasos; i++) destino = direccion.Siguiente(destino);
        return destino;
    }
}