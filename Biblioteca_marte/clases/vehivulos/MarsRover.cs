using MisionMarte.Dominio.Direcciones;

namespace MisionMarte.Dominio.Vehiculos;

/// Avanza de a 1 casilla.
public class MarsRover : Vehiculo
{
    public MarsRover(Marte marte, Coordenada posicion, Direccion direccion)
        : base(marte, posicion, direccion) { }

    protected override int CasillasPorAvance => 1;
    public override string Nombre => "Mars Rover";
    public override char Simbolo => 'R';
}

