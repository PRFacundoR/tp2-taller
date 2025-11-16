using System.Text.Json;

public class Cadeteria
{
    //campos siempre privados
    private string nombre;
    private int telefono;

    private List<Cadetes> cadetes;

    private List<Pedidos> pedidos;

    public string Nombre { get => nombre; set => nombre = value; }
    public int Telefono { get => telefono; set => telefono = value; }
    public List<Cadetes> Cadetes1 { get => cadetes; set => cadetes = value; }

    public List<Pedidos> Pedidos { get => pedidos; set => pedidos = value; }

    public void AsignarPedidos(Pedidos pedidos)
    {

        Pedidos.Add(pedidos);

    }

    public void cambiarEstadoPedido(Pedidos pedidos)
    {
        pedidos.Estado = false;

        pedidos.cadete.PedidosRealizados += 1;
    }

    public List<Pedidos> BorrarPedido(int numero)
    {
        List<Pedidos> pedidosHecho = new List<Pedidos>();

        var pedidosAEliminar = pedidos.FirstOrDefault(p => p.Nro == numero);
        if (pedidosAEliminar != null)
        {

            cambiarEstadoPedido(pedidosAEliminar);


            pedidosHecho.Add(pedidosAEliminar);


            pedidos.Remove(pedidosAEliminar);
        }
        else
        {
            Console.WriteLine("No se encontró un pedido con número.", numero);
        }


        return pedidosHecho;

    }


    /*public void CargarCadetes(string rutaArchivo)
    {
        Cadetes1 = new List<Cadetes>();

        string[] lineas = File.ReadAllLines(rutaArchivo);


        foreach (var l in lineas)
        {

            string[] celdas = l.Split(',');
            Cadetes cadetes = new Cadetes
            {


                Nombre = celdas[0],
                Telefono = int.Parse(celdas[1]),
                Id = int.Parse(celdas[2]),

            };


            Cadetes1.Add(cadetes);

        }

    }*/



    /*public void CargarCadeteria(string rutaArchivo)
    {
        string[] lineas = File.ReadAllLines(rutaArchivo);

        int i = 0;
        foreach (var l in lineas)
        {

            string[] celdas = l.Split(',');
            Cadeteria cadeteria = new Cadeteria();


            cadeteria.Nombre = celdas[0];
            cadeteria.Telefono = int.Parse(celdas[1]);



            i++;
        }
        Pedidos = new List<Pedidos>();
    }*/

    public void CrearInforme(string NombreArchivo, List<Pedidos> pedidos)//HACER UNA LISTA DE PEDIDOS QUE SE CARGUEN LOS PEDIDOS CUANDO EL ESTADO DEL PEDIDO SEA FALSE
    {
        string json = JsonSerializer.Serialize(pedidos);
        File.WriteAllText(NombreArchivo, json);

        //borrar todo lo de pedidosHechos
    }


    public double jornalAcobrar(int idcadete)
    {
        var cadetes1 = cadetes.FirstOrDefault(c => c.Id == idcadete);
        double pagaDeCadete = cadetes1.PedidosRealizados * 500;
        return pagaDeCadete;
    }


    public void AsignarCadeteAPedido(int idcadete, int idpedido)//hace la funcion de la vieja funcion cambiar pedido de cadete
    {
        var cadete = cadetes.FirstOrDefault(c => c.Id == idcadete);
        var pedido = pedidos.FirstOrDefault(p => p.Nro == idpedido);
        pedido.cadete = cadete;

    }
    

    

}