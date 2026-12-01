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

        }
    }
}