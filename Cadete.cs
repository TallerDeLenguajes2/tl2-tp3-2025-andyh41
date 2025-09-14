using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EmpresaCadetes
{
    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private string telefono;
        

        public int Id { get => id; set => id = value; }
        public String Nombre { get => nombre; set => nombre = value; }
        public String Direccion { get => direccion; set => direccion = value; }
        public String Telefono { get => telefono; set => telefono = value; }
       

        private static int NextId = 1;

        public Cadete(string direccion, string telefono)
        {
            Id = NextId++;
            Direccion = direccion;
            Telefono = telefono;
          
        }

    }

}