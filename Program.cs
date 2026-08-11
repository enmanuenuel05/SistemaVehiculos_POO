using System;

namespace SistemaVehiculos
{
    class Program
    {
        static void Main(string[] args)
        {
            Garaje miGaraje = new Garaje();

            Auto miAuto = new Auto("Toyota", "Corolla", 4);
            Moto miMoto = new Moto("Yamaha", "MT-07", true);

            miAuto.Velocidad = 60;
            miMoto.Velocidad = 80;

            miGaraje.AgregarVehiculo(miAuto);
            miGaraje.AgregarVehiculo(miMoto);

            miGaraje.ProbarVehiculos();

            Console.WriteLine("Presione ENTER para salir...");
            Console.ReadLine();
        }
    }
}