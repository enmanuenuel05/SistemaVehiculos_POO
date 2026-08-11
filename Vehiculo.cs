using System;

namespace SistemaVehiculos
{
    public abstract class Vehiculo
    {
        private string marca;
        private string modelo;
        private double velocidad;

        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        public double Velocidad
        {
            get { return velocidad; }
            set 
            { 
                if (value >= 0)
                    velocidad = value; 
            }
        }

        public Vehiculo(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
            Velocidad = 0;
        }

        public abstract void Encender();

        public virtual void MostrarInfo()
        {
            Console.WriteLine("Marca: " + Marca + " | Modelo: " + Modelo + " | Velocidad: " + Velocidad + " km/h");
        }
    }
}