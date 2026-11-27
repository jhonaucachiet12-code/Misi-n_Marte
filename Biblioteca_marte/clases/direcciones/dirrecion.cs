using MisionMarte.Dominio;

namespace MisionMarte.Dominio.Direcciones;

public abstract class Direccion
{
    public static readonly Direccion Norte = new DireccionNorte();
    public static readonly Direccion Sur = new DireccionSur();
    public static readonly Direccion Este = new DireccionEste();
    public static readonly Direccion Oeste = new DireccionOeste();

    public abstract Direccion Izquierda();   // 90° antihorario
    public abstract Direccion Derecha();     // 90° horario
    public abstract Coordenada Siguiente(Coordenada desde);

    
}


public class DireccionNorte : Direccion
    {
        public override Direccion Izquierda() => Oeste;
        public override Direccion Derecha() => Este;
        public override Coordenada Siguiente(Coordenada desde) => desde.Desplazada(0, 1);
        public override string ToString() => "Norte";
    }

    public  class DireccionSur : Direccion
    {
        public override Direccion Izquierda() => Este;
        public override Direccion Derecha() => Oeste;
        public override Coordenada Siguiente(Coordenada desde) => desde.Desplazada(0, -1);
        public override string ToString() => "Sur";
    }

    public class DireccionEste : Direccion
    {
        public override Direccion Izquierda() => Norte;
        public override Direccion Derecha() => Sur;
        public override Coordenada Siguiente(Coordenada desde) => desde.Desplazada(1, 0);
        public override string ToString() => "Este";
    }

    public class DireccionOeste : Direccion
    {
        public override Direccion Izquierda() => Sur;
        public override Direccion Derecha() => Norte;
        public override Coordenada Siguiente(Coordenada desde) => desde.Desplazada(-1, 0);
        public override string ToString() => "Oeste";
    }