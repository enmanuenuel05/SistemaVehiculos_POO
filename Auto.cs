using System;

namespace SistemaVehiculos
{
    public class Auto : Vehiculo
    {
        public int CantidadPuertas { get; set; }

        public Auto(string marca, string modelo, int cantidadPuertas) 
            : base(marca, modelo)
        {
            CantidadPuertas = cantidadPuertas;
        }

        public override void Encender()
        {
            Console.WriteLine("El auto " + Marca + " " + Modelo + " arranco con boton.");
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine("Tipo: Auto | Puertas: " + CantidadPuertas);
        }
    }
}