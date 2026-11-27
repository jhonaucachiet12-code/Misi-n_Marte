using MisionMarte.Dominio;

namespace MisionMarte.Excepciones;


public abstract class MisionMarteException : Exception
{
    protected MisionMarteException(string mensaje) : base(mensaje) { }
}


public  class ColisionConMontaniaException : MisionMarteException
{
    public ColisionConMontaniaException(Coordenada coordenada)
        : base($"Colisión: hay una montaña en {coordenada}, esa casilla no es transitable.") { }
}


public  class FueraDeMarteException : MisionMarteException
{
    public FueraDeMarteException(Coordenada coordenada)
        : base($"La coordenada {coordenada} está fuera del mapa de Marte.") { }
}


public  class ComandoInvalidoException : MisionMarteException
{
    public ComandoInvalidoException(char comando)
        : base($"Comando inválido '{comando}'. Comandos válidos: I, D, A, L.") { }
}
