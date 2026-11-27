namespace MisionMarte.Dominio.Limpieza;


public abstract class ModoLimpieza
    {
        public static readonly ModoLimpieza Activado = new ModoActivado();
        public static readonly ModoLimpieza Desactivado = new ModoDesactivado();

        public abstract ModoLimpieza Alternado();
        public abstract void Procesar(Casilla casilla, DispositivoDeLimpieza dispositivo);
        public abstract override string ToString();

        private sealed class ModoActivado : ModoLimpieza
        {
            public override ModoLimpieza Alternado() => Desactivado;
            public override void Procesar(Casilla casilla, DispositivoDeLimpieza dispositivo) =>
                casilla.SerLimpiadaPor(dispositivo);
            public override string ToString() => "Limpieza ON";
        }

        private sealed class ModoDesactivado : ModoLimpieza
        {
            public override ModoLimpieza Alternado() => Activado;
            public override void Procesar(Casilla casilla, DispositivoDeLimpieza dispositivo) { }
            public override string ToString() => "Limpieza OFF";
        }
    }

public  class DispositivoDeLimpieza
{
    private ModoLimpieza modo = ModoLimpieza.Desactivado;

    // Solo los vehículos (mismo ensamblado) pueden fabricar un dispositivo.
    internal DispositivoDeLimpieza() { }

    public void Alternar() => modo = modo.Alternado();

    internal void ProcesarAlTransitar(Casilla casilla) => modo.Procesar(casilla, this);

    public override string ToString() => modo.ToString();

    
}