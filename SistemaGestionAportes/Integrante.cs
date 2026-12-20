using System;

namespace SistemaGestionAportes
{
    public class Integrante
    {
        // Atributos privados
        private string cedula;
        private string nombres;
        private string cargo;

        // Constructor
        public Integrante(string cedula, string nombres, string cargo)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.cargo = cargo;
        }

        // Propiedades de acceso
        public string Cedula
        {
            get { return cedula; }
        }

        public string Nombres
        {
            get { return nombres; }
        }

        public string Cargo
        {
            get { return cargo; }
        }

        // Método para visualizar información
        public void MostrarInformacion()
        {
            Console.WriteLine("Cedula: " + cedula);
            Console.WriteLine("Nombres: " + nombres);
            Console.WriteLine("Cargo: " + cargo);
        }
    }
}