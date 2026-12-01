using System;

namespace Mesa_de_PartesVMT
{
    public class modificacion
    {
        public static void OrdenarExpedientes(
            string[] codigos,
            string[] documentos,
            string[] tiposDocumentos,
            string[] nombres,
            string[] direcciones,
            string[] razones,
            int contador)
        {
            if (contador == 0)
            {
                Console.WriteLine("No hay expedientes registrados.");
                return;
            }

            Console.Write("Ingrese el código del expediente que desea modificar: ");
            string codigoBuscar = Console.ReadLine();

            int posicion = -1;
      
            for (int i = 0; i < contador; i++)
            {
                if (codigos[i] == codigoBuscar)
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine("No se encontró el expediente.");
                return;
            }
               Console.WriteLine("\n=== DATOS DEL EXPEDIENTE ===");
            Console.WriteLine("Código: " + codigos[posicion]);
            Console.WriteLine("Tipo de documento: " + tiposDocumentos[posicion]);
            Console.WriteLine("Número de documento: " + documentos[posicion]);
            Console.WriteLine("Solicitante: " + nombres[posicion]);
            Console.WriteLine("Dirección: " + direcciones[posicion]);
            Console.WriteLine("Razón del trámite: " + razones[posicion]);

            Console.WriteLine("\n=== MODIFICAR DATOS ===");

            Console.Write("Nuevo tipo de documento: ");
            tiposDocumentos[posicion] = Console.ReadLine();

            Console.Write("Nuevo número de documento: ");
            documentos[posicion] = Console.ReadLine();

            Console.Write("Nuevo nombre del solicitante: ");
            nombres[posicion] = Console.ReadLine();

            Console.Write("Nueva dirección: ");
            direcciones[posicion] = Console.ReadLine();

            Console.Write("Nueva razón del trámite: ");
            razones[posicion] = Console.ReadLine();

            Console.WriteLine("\nExpediente modificado correctamente.");

        }
    }
}
