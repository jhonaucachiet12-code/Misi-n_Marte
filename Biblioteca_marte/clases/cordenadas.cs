namespace MisionMarte.Dominio;

public readonly record struct Coordenada(int X, int Y)
{
    public Coordenada Desplazada(int dx, int dy) => new(X + dx, Y + dy);

    public override string ToString() => $"({X}, {Y})";
}
