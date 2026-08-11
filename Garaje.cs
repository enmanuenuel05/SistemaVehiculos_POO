using System;
using System.Collections.Generic;

namespace SistemaVehiculos
{
    public class Garaje
    {
        private List<Vehiculo> listaVehiculos = new List<Vehiculo>();

        public void AgregarVehiculo(Vehiculo v)
        {
            listaVehiculos.Add(v);
            Console.WriteLine("Vehiculo agregado al garaje.");
        }

        public void ProbarVehiculos()
        {
            Console.WriteLine("\n--- PRUEBA DE VEHICULOS EN EL GARAJE ---");
            foreach (Vehiculo v in listaVehiculos)
            {
                v.Encender();
                v.MostrarInfo();
                Console.WriteLine("----------------------------------");
            }
        }
    }
}