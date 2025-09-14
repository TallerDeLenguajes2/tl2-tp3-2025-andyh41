
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EmpresaCadetes
{
    public enum Estado
    {
        Aceptado,
        EnCurso,
        Finalizado
    }
    public class Pedido
    {
        private int numero;

        private string obs;
        private Cliente cliente;

        Estado estadoPedido;

        private Cadete cadete;

        public int Numero { get => numero; set => numero = value; }
        public String Obs { get => obs; set => obs = value; }
        public Cliente Cliente { get => cliente; set => cliente = value; }
        public Estado EstadoPedido { get => estadoPedido; set => estadoPedido = value; }
        public Cadete Cadete { get => cadete; set => cadete = value; }

        private static int ContadorNumero = 1;

        public Pedido(string obs, string nombre, string direccion, string telefono, string referencia)
        {
            this.cliente = new Cliente(nombre, direccion, telefono, referencia);

            Numero = ContadorNumero++;
            Obs = obs;
            estadoPedido = Estado.Aceptado;
        }

        public void CambiarEstado(Estado estado)
        {
            EstadoPedido = estado;
        }
        
        
    }
}