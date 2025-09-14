
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EmpresaCadetes
{
    public class Cliente
    {
        private string nombre;
        private string direccion;
        private string telefono;
        private string direccionReferencia;

        public String Nombre { get => nombre; set => nombre = value; }
        public String Direccion { get => direccion; set => direccion = value; }
        public String Telefono { get => telefono; set => telefono = value; }
        public String DireccionReferencia { get => direccionReferencia; set => direccionReferencia = value; }


        public Cliente(string nombre, string direccion, string telefono, string referencia)
        {
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            DireccionReferencia = referencia;
        }

        
    }
}