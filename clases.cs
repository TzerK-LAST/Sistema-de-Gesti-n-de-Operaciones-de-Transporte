namespace SistemadeGestióndeOperacionesdeTransporte;
                public class conductor
            {
                public string nombre
            {
                get;
                set;
            }
                public int identificacion
            {
                get;
                set;
            }
                public string estado
            {
                get;
                set;
            }

                public conductor(string nombre, int identificacion, string estado)
                {
                    this.nombre = nombre;
                    this.identificacion = identificacion;
                    this.estado = estado;
                }

                public void mostrarInformacion()
                {
                    Console.WriteLine("Nombre: {0}, ID: {1}, Estado: {2}", nombre, identificacion, estado);
                }
        }

public class vehiculo
{
    public string placa { get; set; }
    public string tipo { get; set; }
    public int capacidad { get; set; }
    public string estado { get; set; }

    public vehiculo(string placa, string tipo, int capacidad) 
    {
        this.placa = placa;
        this.tipo = tipo;
        this.capacidad = capacidad;
        this.estado = "disponible";
    }

    public void mostrarInformacion()
    {
        Console.WriteLine("Placa: {0}, Tipo: {1}, Capacidad: {2}, Estado: {3}", placa, tipo, capacidad, estado);
    }
}

public class servicio
{
    public int identificacion { get; set; }
    public string origen { get; set; }
    public string destino { get; set; }
    public int distancia { get; set; }
    public string estado { get; set; }
    public double costo { get; set; }
    public conductor conductorAsignado { get; set; } // null al inicio
    public vehiculo vehiculoAsignado { get; set; }   // null al inicio

    public servicio(int identificacion, string origen, string destino, int distancia)
    {
        this.identificacion = identificacion;
        this.origen = origen;
        this.destino = destino;
        this.distancia = distancia;
        this.estado = "pendiente"; // siempre inicia pendiente
        this.costo = 0;            // siempre inicia en 0
        this.conductorAsignado = null;
        this.vehiculoAsignado = null;
    }

    public void mostrarInformacion()
    {
        Console.WriteLine("ID: {0} | Origen: {1} | Destino: {2} | Distancia: {3}km | Estado: {4} | Costo: {5}",
            identificacion, origen, destino, distancia, estado, costo);
    }
}