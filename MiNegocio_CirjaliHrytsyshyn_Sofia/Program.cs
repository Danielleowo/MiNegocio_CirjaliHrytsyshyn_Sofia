using System;
using System.Collections;
using System.Collections.Generic;

namespace HealthyProducts;
class Program
{
    static void Main()
    {
List<string> clientes = new List<string>();
        List<decimal> importes = new List<decimal>();
        Dictionary<int, string> tickets = new Dictionary<int, string>();
        int[,] operacionesPorProductoYEntrega = new int[Productos.Length, Entregas.Length];
        int opcion;

        do
        {
            MostrarMenu();
            opcion = LeerOpcion("Selecciona una opción: ", 0, 5);

            switch (opcion)
            {
                case 1:
                    RegistrarVenta(clientes, importes, tickets, operacionesPorProductoYEntrega);
                    break;
                case 2:
                    MostrarCaja(clientes, importes);
                    break;
                case 3:
                    MostrarHistorial(clientes, importes, tickets);
                    break;
                case 4:
                    MostrarInforme(operacionesPorProductoYEntrega, Productos, Entregas);
                    break;
                case 5:
                    MostrarFichaUltimaVenta(clientes, importes);
                    break;
            }
        }
        while (opcion != 0);

        Console.WriteLine();
        Console.WriteLine("Cerrando HealthyProducts...");
        Console.WriteLine("Operaciones realizadas: " + importes.Count);
        Console.WriteLine("Recaudación final: " + Euros(SumarImportes(importes)));
        Console.WriteLine("¡Hasta pronto!");
    }

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("             HEALTHY PRODUCTS             ");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Registrar una nueva venta");
        Console.WriteLine("2. Consultar la caja registradora");
        Console.WriteLine("3. Ver historial y consultar tickets");
        Console.WriteLine("4. Ver informe por producto y entrega");
        Console.WriteLine("5. Ver ficha de la última venta");
        Console.WriteLine("0. Salir");
    }


    static string[] Productos =
    {
        "Pack de Frutas Frescas",
        "Cesta de Verduras Con Envase Ecologico",
        "SuperMix"
    };

    static decimal[] PreciosProductos = { 8.00m, 12.00m, 15.00m };

    static string[] Entregas = { "Recogida en tienda", "Envio a domicilio" };
    static decimal[] SuplementosEntregas = { 0.00m, 3.00m };

    static Dictionary<string, decimal> PreciosExtras = new Dictionary<string, decimal>
    {
        { "Infusion Detox (20 bolsitas)", 2.50m },
        { "SnackBar Energetica BIO", 3.00m },
        { "Miel Pura Artesanal (500g)", 4.00m },
        { "Aceite de Oliva Virgen Extra (250ml)", 5.00m }
    };

    static decimal CalcularPrecioExtras(List<string> elegidos)
    {
        decimal total = 0m;

        foreach (string extra in elegidos)
        {
            if (PreciosExtras.ContainsKey(extra))
            {
                total += PreciosExtras[extra];
            }
        }
        return total;
    }

    static decimal CalcularDescuento(decimal subtotal)
    {
        if (subtotal >= 20.00m)
        {
            return subtotal * 0.15m;
        }
        return 0m;
    }


    static int ElegirConPrecio(string titulo, string[] opciones, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);

        for (int i = 0; i < opciones.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {opciones[i]}: {Euros(precios[i])}");
        }
        return LeerOpcion("Selecciona una opción: ", 1, opciones.Length) - 1;
    }

    static List<string> ElegirExtras(decimal precioBase)
    {
        List<string> disponibles = new List<string>(PreciosExtras.Keys);
        List<string> elegidos = new List<string>();
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("--- PRODUCTOS ADICIONALES PARA ESCOGER ---");
            Console.WriteLine("Todos los productos incluyen garantía de origen ECO.");

            for (int i = 0; i < disponibles.Count; i++)

            {
                string extra = disponibles[i];
                Console.WriteLine($"{i + 1}. Añadir {extra}: {Euros(PreciosExtras[extra])}");
            }

            Console.WriteLine("-1. Quitar un extra añadido");
            Console.WriteLine(" 0. Terminar selección");
            Console.WriteLine("Extras seleccionados: " + elegidos.Count);
            Console.WriteLine("Precio actual provisional: " + Euros(precioBase + CalcularPrecioExtras(elegidos)));
            opcion = LeerOpcion("Selecciona una opción: ", -1, disponibles.Count);

            if (opcion == -1)
            {
                QuitarExtra(elegidos);
            }
            else if (opcion > 0)
            {
                string extra = disponibles[opcion - 1];

                if (elegidos.Contains(extra))
                {
                    Console.WriteLine("Ya has añadido " + extra + ".");
                }
                else
                {
                    elegidos.Add(extra);
                    Console.WriteLine(extra + " añadido.");
                }
            }
        }
        while (opcion != 0);

        return elegidos;
    }

    static void QuitarExtra(List<string> elegidos)
    {
        
        if (elegidos.Count == 0)
        {
            Console.WriteLine("Todavía no has añadido extras.");
            return;
        }

        for (int i = 0; i < elegidos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {elegidos[i]}");
        }

        int opcion = LeerOpcion("Extra que quieres quitar (0 para volver): ", 0, elegidos.Count);
        if (opcion > 0)
        {
            string extra = elegidos[opcion - 1];
            elegidos.RemoveAt(opcion - 1);
            Console.WriteLine("Extra retirado: " + extra + ".");
        }
    }


    static void RegistrarVenta(

        List<string> clientes,
        List<decimal> importes,
        Dictionary<int, string> tickets,
        int[,] operacionesPorProductoYEntrega)

    {
        Console.WriteLine();
        Console.WriteLine("--- Nueva Venta ---");
        string cliente = LeerTextoObligatorio("Nombre del cliente: ");

        int indiceProducto = ElegirConPrecio("--- PRODUCTO PRINCIPAL ---", Productos, PreciosProductos);
        decimal precioBase = PreciosProductos[indiceProducto];

        List<string> extras = ElegirExtras(precioBase);

        int indiceEntrega = ElegirConPrecio("--- FORMA DE ENTREGA ---", Entregas, SuplementosEntregas);
        decimal suplementoEnvio = SuplementosEntregas[indiceEntrega];
        string direccion = "";

        if (indiceEntrega == 1)

        {
            direccion = LeerTextoObligatorio("Dirección de entrega: ");
        }

        decimal precioExtras = CalcularPrecioExtras(extras);
        decimal subtotalProducto = precioBase + precioExtras;
        decimal descuento = CalcularDescuento(subtotalProducto);
        decimal totalVenta = subtotalProducto - descuento + suplementoEnvio;

        string desglose = PrepararDesglose(precioBase, precioExtras, subtotalProducto, descuento, suplementoEnvio, totalVenta);

        Console.WriteLine();
        Console.WriteLine("--- RESUMEN DEL IMPORTE ---");
        Console.WriteLine(desglose);

        decimal importeEntregado = Cobrar(totalVenta);
        decimal cambio = importeEntregado - totalVenta;

        int numeroOperacion = importes.Count + 1;
        string ticket = PrepararTicket(
            numeroOperacion, cliente, indiceProducto, extras, indiceEntrega, direccion,
            desglose, importeEntregado, cambio);

        // Solo se actualizan las estructuras al confirmar y cobrar la operación.

        clientes.Add(cliente);
        importes.Add(totalVenta);
        tickets.Add(numeroOperacion, ticket);
        operacionesPorProductoYEntrega[indiceProducto, indiceEntrega]++;

        Console.WriteLine();
        Console.WriteLine(ticket);
        Console.WriteLine("¡Gracias por comprar en HealthyProducts!");
    }
    static decimal Cobrar(decimal total)
    {
        decimal entregado;

        do
        {
            entregado = LeerImporte("Importe entregado por el cliente: ");
            if (entregado < total)
            {
                Console.WriteLine("Importe insuficiente. Debes introducir de nuevo el importe completo entregado.");
            }
        }
        while (entregado < total);
        return entregado;
    }

    static string PrepararTicket(
        int numeroOperacion,
        string cliente,
        int indiceProducto,
        List<string> extras,
        int indiceEntrega,
        string direccion,
        string desglose,
        decimal entregado,
        decimal cambio)
    {
        string texto = "======================================\n"
            + "       HEALTHY PRODUCTS - TICKET      \n"
            + "======================================\n"
            + "Operación número: " + numeroOperacion + "\n"
            + "Cliente: " + cliente + "\n"
            + "Producto principal: " + Productos[indiceProducto] + "\n"
            + "Extras adicionales:";

        if (extras.Count == 0)
        {
            texto += "\n  Ninguno";
        }
        else
        {
            foreach (string extra in extras)
            {
                texto += $"\n  - {extra}";
            }
        }

        texto += $"\nEntrega: {Entregas[indiceEntrega]}";
        if (indiceEntrega == 1)
        {
            texto += $"\nDirección: {direccion}";
        }

        texto += "\n--------------------------------------------------\n"
            + desglose
            + "\n--------------------------------------------------\n"
            + $"Entregado:         {Euros(entregado)}\n"
            + $"Cambio:            {Euros(cambio)}\n"
            + "==================================================";
        return texto;
    }

    static string PrepararDesglose(
        decimal precioBase,
        decimal extras,
        decimal subtotal,
        decimal descuento,
        decimal suplemento,
        decimal total)
    {

        return $"Precio base:       {Euros(precioBase)}\n"
            + $"Extras:            {Euros(extras)}\n"
            + $"Subtotal producto: {Euros(subtotal)}\n"
            + $"Descuento:        -{Euros(descuento)}\n"
            + $"Suplemento envío:  {Euros(suplemento)}\n"
            + $"TOTAL A PAGAR:     {Euros(total)}";
    }

    static decimal SumarImportes(List<decimal> importes)
    {
        decimal suma = 0m;

        foreach (decimal importe in importes)
        {
            suma += importe;
        }

        return suma;
    }

    static void MostrarCaja(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.WriteLine("         CAJA REGISTRADORA DEL DÍA         ");
        Console.WriteLine("===========================================");

        if (importes.Count == 0)
        {
            Console.WriteLine("Todavía no se ha registrado ninguna venta.");
            return;
        }

        decimal recaudacion = SumarImportes(importes);
        int posicionMaximo = 0;

        for (int i = 1; i < importes.Count; i++)
        {
            if (importes[i] > importes[posicionMaximo])
            {
                posicionMaximo = i;
            }
        }

        Console.WriteLine("Operaciones realizadas: " + importes.Count);
        Console.WriteLine("Recaudación total: " + Euros(recaudacion));
        Console.WriteLine("Importe medio: " + Euros(recaudacion / importes.Count));
        Console.WriteLine("Operación más cara: " + Euros(importes[posicionMaximo]));
        Console.WriteLine("Cliente de la operación más cara: " + clientes[posicionMaximo]);
    }

    static void MostrarHistorial(
        List<string> clientes, List<decimal> importes, Dictionary<int, string> tickets)
    {
        Console.WriteLine();
        Console.WriteLine("--- HISTORIAL DE VENTAS ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("El historial está vacío.");
            return;
        }

        for (int i = 0; i < importes.Count; i++)
        {
            Console.WriteLine("#{0}  {1}  {2}", i + 1, clientes[i], Euros(importes[i]));
        }

        int numero;

        do
        {
            numero = LeerEntero("Número de ticket (0 para volver): ");

            if (tickets.ContainsKey(numero))
            {
                Console.WriteLine();
                Console.WriteLine(tickets[numero]);
            }
            else if (numero != 0)
            {
                Console.WriteLine("No hay ningún ticket con ese número.");
            }
        }
        while (numero != 0);

    }

    static void MostrarInforme(int[,] operaciones, string[] productos, string[] entregas)
    {
        const string separador = " | ";

        Console.WriteLine();
        Console.WriteLine("--- OPERACIONES POR PRODUCTO Y ENTREGA ---");
        Console.Write("Producto");

        foreach (string entrega in entregas)
        {
            Console.Write(separador + entrega);
        }

        Console.Write(separador + "Total");
        Console.WriteLine();

        int[] totalesPorEntrega = new int[operaciones.GetLength(1)];
        int totalGeneral = 0;

        for (int fila = 0; fila < operaciones.GetLength(0); fila++)

        {
            Console.Write(productos[fila]);
            int totalFila = 0;

            for (int columna = 0; columna < operaciones.GetLength(1); columna++)
            {
                int cantidad = operaciones[fila, columna];
                Console.Write(separador + cantidad);
                totalFila += cantidad;
                totalesPorEntrega[columna] += cantidad;
            }
            Console.Write(separador + totalFila);
            Console.WriteLine();
            totalGeneral += totalFila;
        }
        Console.Write("Total");
        foreach (int totalEntrega in totalesPorEntrega)
        {
            Console.Write(separador + totalEntrega);
        }
        Console.Write(separador + totalGeneral);
        Console.WriteLine();
    }

    static void MostrarFichaUltimaVenta(List<string> clientes, List<decimal> importes)
    {
        Console.WriteLine();
        Console.WriteLine("--- FICHA DE LA ÚLTIMA VENTA ---");

        if (importes.Count == 0)
        {
            Console.WriteLine("Todavía no se ha registrado ninguna venta.");
            return;
        }
        int ultimo = importes.Count - 1;
        ArrayList ficha = new ArrayList();
        ficha.Add(ultimo + 1);
        ficha.Add(clientes[ultimo]);
        ficha.Add(importes[ultimo]);

        Console.WriteLine("Operación número: {0}", ficha[0]);
        Console.WriteLine("Cliente: {0}", ficha[1]);
        Console.WriteLine("Total: {0}", Euros(Convert.ToDecimal(ficha[2])));
    }

    static string LeerLinea(string mensaje)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();
        return texto ?? "";
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;
        do
        {
            texto = LeerLinea(mensaje).Trim();
            if (texto == "")
            {
                Console.WriteLine("Este dato es obligatorio.");
            }
        }
        while (texto == "");
        return texto;
    }
    static int LeerEntero(string mensaje)
    {
        int numero;
        while (!int.TryParse(LeerLinea(mensaje).Trim(), out numero))
        {
            Console.WriteLine("Introduce un número entero válido.");
        }
        return numero;
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;
        do
        {
            opcion = LeerEntero(mensaje);
            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine($"Selecciona una opción entre {minimo} y {maximo}.");
            }
        }
        while (opcion < minimo || opcion > maximo);
        return opcion;
    }

    static decimal LeerImporte(string mensaje)
    {
        decimal importe;

        do
        {
            while (!decimal.TryParse(LeerLinea(mensaje).Trim(), out importe))
            {
                Console.WriteLine("Introduce un importe numérico válido.");
            }

            if (importe < 0m || importe > 10000m)
            {
                Console.WriteLine("Introduce un importe entre 0 y 10000.");
            }
        }
        while (importe < 0m || importe > 10000m);

        return importe;
    }
    static string Euros(decimal importe)
    {
        return importe.ToString("F2") + " euros";
    }
}

// Odio
// La
// Fecha
// De
// Entrega
// Tengo
// Que
// Irme
// De
// Viaje
