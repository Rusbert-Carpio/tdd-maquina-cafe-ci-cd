using MaquinaCafe.Core;

MaquinaDeCafe maquinaDeCafe = new();

maquinaDeCafe.SetCafetera(new Cafetera(50));
maquinaDeCafe.SetVasosPequeno(new Vaso(5, 3));
maquinaDeCafe.SetVasosMediano(new Vaso(5, 5));
maquinaDeCafe.SetVasosGrande(new Vaso(5, 7));
maquinaDeCafe.SetAzucarero(new Azucarero(20));

Console.WriteLine("=== Máquina de Café ===");
Console.WriteLine("Tamaños disponibles: pequeño, mediano, grande");
Console.Write("Seleccione el tamaño del vaso: ");
string tipo = Console.ReadLine() ?? string.Empty;

Console.Write("Cantidad de azúcar: ");
string entradaAzucar = Console.ReadLine() ?? "0";
int cantidadAzucar = int.TryParse(entradaAzucar, out int azucar) ? azucar : 0;

Vaso? vaso = maquinaDeCafe.GetTipoDeVaso(tipo);
string resultado = maquinaDeCafe.GetVasoDeCafe(vaso, 1, cantidadAzucar);

Console.WriteLine(resultado);
