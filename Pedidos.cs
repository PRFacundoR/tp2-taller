    public class Pedidos
    {
        private int nro;
        private string obs;

        private Cliente cliente;

        private bool estado = false;
        
        public Cadetes cadete{ get; set; }

        public Pedidos(int nro, string obs, Cliente cliente, bool estado)
    {
        this.Nro = nro;
        this.Obs = obs;
        this.Cliente1 = cliente;
        this.estado = estado;
    }

    
        public bool Estado { get => estado; set => estado = value; }
        public int Nro { get => nro; set => nro = value; }
        public string Obs { get => obs; set => obs = value; }
        public Cliente Cliente1 { get => cliente; set => cliente = value; }

    public void VerDireccionCliente()
        {
            Console.WriteLine($"La direccion del cliente es:  {cliente.Direccion}");
        }

        public void VerDatosCliente()
        {
            Console.WriteLine($"La direccion del cliente es:  {cliente.Direccion}");
            Console.WriteLine($"El telefo del cliente es:  {cliente.Telefono}");
            Console.WriteLine($"Los datos referencia del cliente son:  {cliente.DatosReferenciaDireccion}");
            Console.WriteLine($"El nombre del cliente es:  {cliente.Nombre}");
        }
    }