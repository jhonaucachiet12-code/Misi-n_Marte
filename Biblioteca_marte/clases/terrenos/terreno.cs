using MisionMarte.Excepciones;

namespace MisionMarte.Dominio.Terrenos;


public abstract class Terreno
{
    public static readonly Terreno PisoLimpio = new TerrenoPisoLimpio();
    public static readonly Terreno PisoSucio = new TerrenoPisoSucio();
    public static readonly Terreno Montania = new TerrenoMontania();

    public abstract void VerificarTransitable(Coordenada coordenada);
    public abstract Terreno Limpiado();
    public abstract char Simbolo { get; }

    
}

public  class TerrenoPisoLimpio : Terreno
    {
        public override void VerificarTransitable(Coordenada coordenada) { }
        public override Terreno Limpiado() => this;
        public override char Simbolo => '.';
        public override string ToString() => "Piso Limpio";
    }

    public  class TerrenoPisoSucio : Terreno
    {
        public override void VerificarTransitable(Coordenada coordenada) { }
        public override Terreno Limpiado() => PisoLimpio;
        public override char Simbolo => '*';
        public override string ToString() => "Piso Sucio";
    }

    public  class TerrenoMontania : Terreno
    {
        public override void VerificarTransitable(Coordenada coordenada) =>
            throw new ColisionConMontaniaException(coordenada);

        // Nunca se llega a limpiar una montaña porque no se puede transitar.
        public override Terreno Limpiado() => this;
        public override char Simbolo => '^';
        public override string ToString() => "Montaña";
    }