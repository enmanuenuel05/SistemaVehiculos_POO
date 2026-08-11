using System;

namespace SistemaVehiculos
{
    public class Moto : Vehiculo
    {
        public bool TieneCascoIncluido { get; set; }

        public Moto(string marca, string modelo, bool tieneCasco) 
            : base(marca, modelo)
        {
            TieneCascoIncluido = tieneCasco;
        }

        public override void Encender()
        {
            Console.WriteLine("La moto " + Marca + " " + Modelo + " encendio por pedal.");
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine("Tipo: Moto | Incluye Casco: " + (TieneCascoIncluido ? "Si" : "No"));
        }
    }
}