using MisionMarte.Dominio.Direcciones;

namespace MisionMarte.Dominio.Vehiculos;

/// Avanza 3 casillas seguidas, interactuando con cada una de las intermedias.
public  class MarsCar : Vehiculo
{
    public MarsCar(Marte marte, Coordenada posicion, Direccion direccion)
        : base(marte, posicion, direccion) { }

    protected override int CasillasPorAvance => 3;
    public override string Nombre => "Mars Car";
    public override char Simbolo => 'C';
}