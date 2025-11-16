// See https://aka.ms/new-console-template for more information


using System.Data.Common;

string texto;

Cadeteria cadeteria = new Cadeteria();

Console.WriteLine("Elija fuente de datos: 1-CSV, 2-JSON");
string opcion = Console.ReadLine();

IAccesoADatos acceso;
if (opcion == "1")
    acceso = new AccesoADatosCSV();
else
    acceso = new AccesoADatosJSON();

cadeteria=acceso.LeerCadeteria("cadeteria.csv");
cadeteria.Cadetes1=acceso.LeerCadetedes("cadetes.csv");


List<Pedidos> pedidosRealizado = new List<Pedidos>();


int idped = 0;
do
{

    Console.WriteLine("Ingrese si quiere 1: dar de alta pedido, 2: asignar a cadete o cambiar cadete, 3:borrarPedido, 4:Ver paga del cadete, 7:crearInforme, 9: terminar");
    texto = Console.ReadLine();

    switch (texto)
    {
        case "1":

            string[] datosDelPedido = new string[5];

            Console.WriteLine("Ingrese en el siguiente orden los datos");
            Console.WriteLine("Nombre del pedido");
            Console.WriteLine("Nombre del cliente");
            Console.WriteLine("Dirrecion del pedido");
            Console.WriteLine("Telefono");
            Console.WriteLine("Alguna observacion");

            for (int i = 0; i < 5; i++)
            {
                datosDelPedido[i] = Console.ReadLine();
            }

            Pedidos pedido = new Pedidos(idped++, datosDelPedido[0], new Cliente(datosDelPedido[1], datosDelPedido[2], int.Parse(datosDelPedido[3]), datosDelPedido[4]), true);

            cadeteria.AsignarPedidos(pedido);


            break;
        case "2":
            Console.WriteLine("Ingrese el id del cadete");
            int idcadete = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el id del pedido");
            int idpedido = int.Parse(Console.ReadLine());

            cadeteria.AsignarCadeteAPedido(idcadete, idpedido);


            break;
        case "3":

            Console.WriteLine("Ingrese el id del pedido a borrar");
            int idPedidoBorrar = int.Parse(Console.ReadLine());
            pedidosRealizado = cadeteria.BorrarPedido(idPedidoBorrar);

            break;
        case "4": 
            Console.WriteLine("Ingrese el id del cadete");
            int idcadete1 = int.Parse(Console.ReadLine());

            Console.WriteLine("La paga del cadete es: ", cadeteria.jornalAcobrar(idcadete1));
            break;
        case "7":
            cadeteria.CrearInforme("cadeteria.json", pedidosRealizado);
            break;


    }


} while (texto != "9");
