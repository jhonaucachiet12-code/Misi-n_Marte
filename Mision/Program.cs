using MisionMarte.Dominio;
using MisionMarte.Dominio.Direcciones;
using MisionMarte.Dominio.Vehiculos;
using MisionMarte.Excepciones;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Mapa 10x8. Fila de arriba = Norte (y = 7), fila de abajo = Sur (y = 0).
//   '.' Piso Limpio   '*' Piso Sucio   '^' Montaña
var marte = new Marte(
    "..........",   // y = 7
    "..^.......",   // y = 6
    "..*....^..",   // y = 5
    "..*.......",   // y = 4
    "..*..***..",   // y = 3
    "......^...",   // y = 2
    ".***......",   // y = 1
    ".........."    // y = 0
);

var rover = new MarsRover(marte, new Coordenada(0, 1), Direccion.Este);
var car = new MarsCar(marte, new Coordenada(4, 3), Direccion.Este);

// Polimorfismo: tratamos a los dos como "Vehiculo".
Vehiculo[] flota = { rover, car };

Titulo("Estado inicial");
MostrarMapa();

// ---------------------------------------------------------------------
Titulo("1) Mismo comando 'Avanzar' sin limpieza: cada uno se mueve distinto");
foreach (var v in flota) Paso(v, "A", "Avanzar");
MostrarMapa();
Console.WriteLine("-> El Rover avanzó 1 casilla y el Car 3. Ninguno limpió (modo OFF).");

// ---------------------------------------------------------------------
Titulo("2) Limpieza activada");
Paso(rover, "L", "Activar limpieza");
Paso(rover, "AA", "Avanzar x2");
Console.WriteLine("-> El Rover limpió (2,1) y (3,1), una por cada avance.");

Paso(car, "L", "Activar limpieza");
Paso(car, "DD", "Girar derecha x2 (queda mirando al Oeste)");
Paso(car, "A", "Avanzar");
Console.WriteLine("-> El Car limpió las 3 casillas que recorrió: (6,3), (5,3) y (4,3) quedaron limpias.");
MostrarMapa();

// ---------------------------------------------------------------------
Titulo("3) Colisión con montaña en casilla de destino (Rover)");
var rover2 = new MarsRover(marte, new Coordenada(6, 1), Direccion.Norte);
Paso(rover2, "A", "Avanzar hacia la montaña en (6,2)");

// ---------------------------------------------------------------------
Titulo("4) Colisión con montaña en casilla INTERMEDIA (Car)");
var car2 = new MarsCar(marte, new Coordenada(2, 3), Direccion.Norte);
Paso(car2, "L", "Activar limpieza");
Console.WriteLine("   Trayecto: (2,4) sucio -> (2,5) sucio -> (2,6) MONTAÑA");
Paso(car2, "A", "Avanzar");
MostrarMapa(rover2, car2);
Console.WriteLine("-> El Car quedó en (2,3) y NO limpió (2,4) ni (2,5): el movimiento se canceló entero.");

Paso(car2, "I", "Girar izquierda (Oeste)");
Paso(car2, "D", "Girar derecha (Norte de nuevo)");

// ---------------------------------------------------------------------
Titulo("5) Salirse del mapa y comandos inválidos");
var car3 = new MarsCar(marte, new Coordenada(8, 7), Direccion.Este);
Paso(car3, "A", "Avanzar 3 casillas desde el borde Este");
Paso(rover, "X", "Comando desconocido");
Paso(rover, "ILAZ", "Secuencia con una 'Z' inválida al final");
Console.WriteLine("-> La secuencia se validó antes de ejecutarse: el Rover no hizo ninguno de los comandos.");

// ---------------------------------------------------------------------
Titulo("6) Inicialización inválida");
try
{
    _ = new MarsRover(marte, new Coordenada(2, 6), Direccion.Sur);
}
catch (MisionMarteException ex)
{
    Error($"No se puede crear un vehículo sobre una montaña: {ex.Message}");
}

Titulo("Estado final");
MostrarMapa(rover2, car2, car3);

// =====================================================================
void Paso(Vehiculo v, string comandos, string descripcion)
{
    Console.WriteLine($"\n[{v.Nombre}] {descripcion}  (\"{comandos}\")");
    try
    {
        v.Ejecutar(comandos);
        Console.WriteLine($"   OK  -> {v}");
    }
    catch (MisionMarteException ex)
    {
        Error(ex.Message);
        Console.WriteLine($"   Queda -> {v}");
    }
}

void MostrarMapa(params Vehiculo[] extra)
{
    Console.WriteLine();
    Console.WriteLine(marte.Dibujar(flota.Concat(extra).ToArray()));
    Console.WriteLine("   Leyenda: . limpio  * sucio  ^ montaña  R rover  C car");
    foreach (var v in flota.Concat(extra)) Console.WriteLine($"   {v}");
}

static void Titulo(string texto)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 70));
    Console.WriteLine(texto);
    Console.WriteLine(new string('=', 70));
}

static void Error(string mensaje)
{
    var anterior = Console.ForegroundColor;
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"   ERROR: {mensaje}");
    Console.ForegroundColor = anterior;
}

