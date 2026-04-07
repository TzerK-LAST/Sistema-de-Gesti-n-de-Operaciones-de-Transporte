using SistemadeGestióndeOperacionesdeTransporte;
void Sistematizacion()
{
    List<conductor> conductores = new List<conductor>();
    List<vehiculo> vehiculos = new List<vehiculo>();
    List<servicio> servicios = new List<servicio>();
    bool activacion = true;
    while (activacion)
    {
        Console.WriteLine("-----Sistema de Gestión de Transporte  ---");
        Console.WriteLine("1. registro de conductores");
        Console.WriteLine("2. Registro de vehículos");
        Console.WriteLine("3. Registro de Servicio");
        Console.WriteLine("4. Asignación de recursos");
        Console.WriteLine("5. Inicio del servicio");
        Console.WriteLine("6. Finalización del servicio");
        Console.WriteLine("7. Consulta de servicios");
        Console.WriteLine("8. Consulta de recursos");
        Console.WriteLine("9. Reportes operativos");
        Console.WriteLine("10. salir");
        string eleccion = Console.ReadLine();

        switch (eleccion)
        {
            case "1":
            {
                Console.WriteLine("ingresa el nombre");
                string nombre = Console.ReadLine();
                Console.WriteLine("Ingresa Identificación:");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int identificacion))
                {
                    Console.WriteLine("Identificación válida: " + identificacion);
                }
                else
                {
                    Console.WriteLine("Error: debes ingresar un número válido");
                    break;
                }

                // funciones de guardado de datos
                conductor nuevo = new conductor(nombre, identificacion, "activo");
                conductores.Add(nuevo);
                Console.WriteLine("Conductor registrado!");
                break;
            }
            case "2":
            {
                Console.WriteLine("ingresa la placa");
                string placa = Console.ReadLine();
                Console.WriteLine("ingresa el tipo de vehiculo");
                string tipo = Console.ReadLine();
                Console.WriteLine("ingresa la capacidad");
                int capacidad = int.Parse(Console.ReadLine());

                if (capacidad <= 0)
                {
                    Console.WriteLine("Error: la capacidad debe ser mayor a cero.");
                }
                else
                {
                    // funciones de guardado de datos
                    vehiculo nuevo = new vehiculo(placa, tipo, capacidad);
                    vehiculos.Add(nuevo);
                    Console.WriteLine("Vehículo registrado!");
                }

                break;
            }
            case "3":
            {
                Console.WriteLine("Registro de servicios de transporte:");
                Console.WriteLine("ID del servicio:");
                int identificacion = int.Parse(Console.ReadLine());
                if (identificacion <= 0)
                {
                    Console.WriteLine("Error: el ID debe ser mayor a cero.");
                    break;
                }

                Console.WriteLine("Origen del servicio:");
                string origen = Console.ReadLine();
                if (string.IsNullOrEmpty(origen))
                {
                    Console.WriteLine("Error: el origen no puede estar vacío.");
                    break;
                }

                Console.WriteLine("Destino del servicio:");
                string destino = Console.ReadLine();
                if (string.IsNullOrEmpty(destino))
                {
                    Console.WriteLine("Error: el destino no puede estar vacío.");
                    break;
                }

                Console.WriteLine("Distancia en km:");
                int distancia = int.Parse(Console.ReadLine());
                if (distancia <= 0)
                {
                    Console.WriteLine("Error: la distancia debe ser mayor a cero.");
                    break;
                }

                // funciones de guardado de datos
                servicio nuevo = new servicio(identificacion, origen, destino, distancia);
                servicios.Add(nuevo);
                Console.WriteLine("Servicio registrado!");
                break;
            }
            case "4":
                // aqui creo una nueva switch donde se hace el menu del parte 4
                bool active = true;
                {
                    while (active) {
                    Console.WriteLine("--- Menú Asignación ---");
                    Console.WriteLine("1. Ver servicios");
                    Console.WriteLine("2. Ver conductores y vehiculos");
                    Console.WriteLine("3. Asignar");
                    Console.WriteLine("4. Volver");
                    string opcion = Console.ReadLine();
                    switch (opcion)
                    {
                        case "1": {
                        foreach (servicio sv in servicios)
                        { 
                            sv.mostrarInformacion();
                        }
                        break;
                        }
                        case "2":
                        {
                        Console.WriteLine("--- Conductores ---");
                        foreach (conductor c in conductores)
                        { 
                            c.mostrarInformacion();
                        }
                        Console.WriteLine("--- Vehiculos ---");
                        foreach (vehiculo v in vehiculos)
                        {
                            v.mostrarInformacion();
                        }
                        break; }
                        case "3":
                        {
                            // buscar servicio por origen - ignorando mayúsculas
                            Console.WriteLine("Nombre del origen del servicio:");
                            string nombreOrigen = Console.ReadLine().ToLower(); 

                            servicio s = null;
                            foreach (servicio sv in servicios)
                            {
                                if (sv.origen.ToLower() == nombreOrigen) 
                                s = sv;
                            }

                            if (s == null) { Console.WriteLine("Servicio no encontrado."); break; }

                            // buscar conductor por nombre - ignorando mayúsculas
                            Console.WriteLine("--- Conductores activos ---");
                            foreach (conductor c in conductores)
                            {
                            if (c.estado == "activo")
                            c.mostrarInformacion();
                            }

                            Console.WriteLine("Nombre del conductor:");
                            string nombreConductor = Console.ReadLine().ToLower(); 

                            conductor cElegido = null;
                            foreach (conductor c in conductores)
                            {
                            if (c.nombre.ToLower() == nombreConductor && c.estado == "activo") 
                            cElegido = c;
                            }

                            if (cElegido == null) { Console.WriteLine("Conductor no encontrado."); break; }

                            // buscar vehiculo por placa - ignorando mayúsculas
                            Console.WriteLine("--- Vehiculos disponibles ---");
                            foreach (vehiculo v in vehiculos)
                            {
                            if (v.estado == "disponible")
                            v.mostrarInformacion();
                            }

                            Console.WriteLine("Placa del vehiculo:");
                            string placa = Console.ReadLine().ToLower();

                            vehiculo vElegido = null;
                            foreach (vehiculo v in vehiculos)
                            {
                            if (v.placa.ToLower() == placa && v.estado == "disponible")
                            vElegido = v;
                            }

                            if (vElegido == null) { Console.WriteLine("Vehiculo no encontrado."); break; }

                            s.conductorAsignado = cElegido;
                            s.vehiculoAsignado = vElegido;
                            cElegido.estado = "en servicio";
                            vElegido.estado = "en servicio";

                            Console.WriteLine("Asignado!");
                            break; }
                        case "4":
                        {
                        active = false;
                        break;} 
                    }
                    } 
                    
                    break; }
            case "5":
            {
                Console.WriteLine("----------Inicio del servicio-----------");
                    Console.WriteLine("Origen del servicio a iniciar:");
                    string origen = Console.ReadLine().ToLower();

                    servicio s = null;
                    foreach (servicio sv in servicios)
                    {
                        if (sv.origen.ToLower() == origen)
                            s = sv;
                    }
                    
                    if (s == null) { Console.WriteLine("Servicio no encontrado."); break; }

                    if (s.conductorAsignado == null) { Console.WriteLine("Falta conductor."); break; }

                    if (s.vehiculoAsignado == null) { Console.WriteLine("Falta vehiculo."); break; }

                    if (s.estado != "pendiente") { Console.WriteLine("El servicio no está pendiente."); break; }
                    
                     // si todo funciona se inicia 
                    s.estado = "en curso";
                    Console.WriteLine("Servicio iniciado!");

                break;}
            case "6":
            {
                
                Console.WriteLine("----------Finalización del servicio-----------");
                string origen = Console.ReadLine().ToLower();

                servicio s = null;
                foreach (servicio sv in servicios)
                {
                    if (sv.origen.ToLower() == origen)
                        s = sv;
                }
                    
                if (s == null) { Console.WriteLine("Servicio no encontrado."); break; }
                if (s.estado != "en curso") { Console.WriteLine("El servicio no está en curso."); break; }
                
                
                // finalizacion del servicio
                s.estado = "finalizado";
                s.conductorAsignado.estado = "activo";       
                s.vehiculoAsignado.estado = "disponible";    
                s.costo = s.distancia * 1500;
                
                Console.WriteLine("Servicio finalizado! Costo: " + s.costo);

                break;}
            case "7":
            {
                {
                    Console.WriteLine("--- Lista de Servicios ---");
                    foreach (servicio sv in servicios)
                    {
                        sv.mostrarInformacion();

                        if (sv.conductorAsignado != null)
                            Console.WriteLine("Conductor: " + sv.conductorAsignado.nombre);
                        else
                            Console.WriteLine("Conductor: sin asignar");

                        if (sv.vehiculoAsignado != null)
                            Console.WriteLine("Vehiculo: " + sv.vehiculoAsignado.placa);
                        else
                            Console.WriteLine("Vehiculo: sin asignar");

                        Console.WriteLine("---");
                    }
                    break;
                }
            }
            case "8":
                {
                    Console.WriteLine("--- Conductores ---");
                    foreach (conductor c in conductores)
                    {
                        c.mostrarInformacion();
                    }

                    Console.WriteLine("--- Vehiculos ---");
                    foreach (vehiculo v in vehiculos)
                    {
                        v.mostrarInformacion();
                    }
                    break;
                }
            case "9":
            {
                    Console.WriteLine("--- Reportes Operativos ---");

                
                    int totalServicios = 0;
                    int serviciosEnCurso = 0;
                    int serviciosFinalizados = 0;
                    double totalIngresos = 0;
                    int conductoresDisponibles = 0;
                    int conductoresEnServicio = 0;
                    int vehiculosDisponibles = 0;
                    int vehiculosEnServicio = 0;

                
                    foreach (servicio sv in servicios)
                    {
                        totalServicios++;

                        if (sv.estado == "en curso")
                            serviciosEnCurso++;

                        if (sv.estado == "finalizado")
                        {
                            serviciosFinalizados++;
                            totalIngresos += sv.costo;
                        }
                    }

                
                    foreach (conductor c in conductores)
                    {
                        if (c.estado == "activo")
                            conductoresDisponibles++;
                        else if (c.estado == "en servicio")
                            conductoresEnServicio++;
                    }
                
                    foreach (vehiculo v in vehiculos)
                    {
                        if (v.estado == "disponible")
                            vehiculosDisponibles++;
                        else if (v.estado == "en servicio")
                            vehiculosEnServicio++;
                    }

                    // muestra resultados
                    Console.WriteLine("Total servicios: " + totalServicios);
                    Console.WriteLine("Servicios en curso: " + serviciosEnCurso);
                    Console.WriteLine("Servicios finalizados: " + serviciosFinalizados);
                    Console.WriteLine("Total ingresos: " + totalIngresos);
                    Console.WriteLine("---");
                    Console.WriteLine("Conductores disponibles: " + conductoresDisponibles);
                    Console.WriteLine("Conductores en servicio: " + conductoresEnServicio);
                    Console.WriteLine("---");
                    Console.WriteLine("Vehiculos disponibles: " + vehiculosDisponibles);
                    Console.WriteLine("Vehiculos en servicio: " + vehiculosEnServicio);
                    break;
                
            }
            case "10":
            {
                Console.WriteLine("---saliendo del proceso---");
                activacion = false;
                break;
            }
            default:
            {
                Console.WriteLine("error escriba su repuesta");
                
                break;
            }
            }
        
        }
    }







Sistematizacion();
