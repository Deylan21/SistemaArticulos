using System.Runtime.CompilerServices;

string[] nombre = new string[5];
int[] edad = new int[] {20, 25, 30, 35, 40};

string[] articulo = new string[2];
float [] precio = new float[2];


void ingresarArticulos()
{
    for (int i = 0; i < articulo.Length; i++)
    {
        Console.WriteLine("Ingrese el nombre del articulo: ");
        articulo[i] = Console.ReadLine();
        Console.WriteLine("Ingrese el precio del articulo: ");
        precio[i] = float.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad del articulo: ");

    }
}
void listadoArticulos()
{
    Console.WriteLine("Listado de articulos: ");
    for (int i = 0; i < articulo.Length; i++)
    {
        Console.WriteLine("Nombre de articulo: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(articulo[i]);
        Console.WriteLine("Precio: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(precio[i]);
        Console.ResetColor();

    }
}
void buscarArticulos()
{
    Console.WriteLine("Ingrese el nombre del articulo a buscar: ");
    string articuloBuscado = Console.ReadLine();
    int indice = 0;
    while ((indice < articulo.Length) && (articulo[indice] != articuloBuscado))
    {
        indice++;
    }
    if (indice < articulo.Length)
    {
        Console.WriteLine("Articulo encontrado: " + articulo[indice] + " Precio: " + precio[indice]);
    }
    else
    {
        Console.WriteLine("Articulo no encontrado");
    }
    // Aquí puedes agregar lógica para mostrar el resultado de la búsqueda si lo deseas
}
void modificarArticulos()
{
    Console.WriteLine("Ingrese el nombre del articulo a modificar: ");
    string articuloBuscado = Console.ReadLine();
    int indice = 0;
    while ((indice < articulo.Length) && (articulo[indice] != articuloBuscado))
    {
        indice++;
    }
    if (indice < articulo.Length)
    {
        Console.WriteLine("Articulo encontrado: " + articulo[indice] + " Precio: " + precio[indice]);
        Console.WriteLine("Ingrese el nuevo precio: ");
        precio[indice] = float.Parse(Console.ReadLine());
        Console.WriteLine("Precio modificado");
    }
    else
    {
        Console.WriteLine("Articulo no encontrado");
    }
}
void menu()
{
    int opcion;
    do
    {
        Console.WriteLine("1- Ingresar articulos");
        Console.WriteLine("2- listado articulos");
        Console.WriteLine("3- buscar");
        Console.WriteLine("4- modoficar");
        Console.WriteLine("5- Salir");
        opcion = int.Parse(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                ingresarArticulos();
                break;
            case 2:
                listadoArticulos();
                break;
            case 3:
                buscarArticulos();
                break;
            case 4:
                modificarArticulos();
                break;
            case 5:
                Console.WriteLine("Saliendo...");
                break;
            default:
                Console.WriteLine("Opcion no valida");
                break;
        }
    } while (opcion!=3);
    

}

//for (int i = 0; i < 5; i++)
//{
//    Console.WriteLine("Ingrese la edad: ");
//    edad[i] = int.Parse(Console.ReadLine());
//    Console.WriteLine(edad[i]);
//}
menu();

