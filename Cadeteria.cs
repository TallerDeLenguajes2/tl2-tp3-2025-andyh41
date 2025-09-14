using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EmpresaCadetes
{
    public class Cadeteria
    {
        private string nombre;
        private string telefono;
        private List<Cadete> listadoCadetes;
        private List<Pedido> listadoPedidos;

        public String Nombre { get => nombre; set => nombre = value; }
        public String Telefono { get => telefono; set => telefono = value; }
        public List<Cadete> ListadoCadetes { get => listadoCadetes; set => listadoCadetes = value; }
        public List<Pedido> ListadoPedidos { get => listadoPedidos; set => listadoPedidos = value; }

        public Cadeteria(string nombre, string direccion)
        {
            Nombre = nombre;
            Telefono = telefono;
            ListadoCadetes = new List<Cadete>();
            ListadoPedidos = new List<Pedido>();
        }

        // Modifique todos los métodos públicos de las clases de manera tal que ésta sólo 
        //reciba datos primitivos (datos del tipo string, double,int, etc)
        // cambiar? tambien cambiar estadopedido
        public void AgregarCadete(Cadete cad)
        {
            listadoCadetes.Add(cad);
        }

        public void AgregarPedido(Pedido ped)
        {
            listadoPedidos.Add(ped);
        }



        public void Asignarpedido(int idcadete, int idpedido)
        {
            foreach (Cadete cad in ListadoCadetes)
            {
                if (cad.Id == idcadete)
                {
                    foreach (Pedido ped in ListadoPedidos)
                    {
                        if (ped.Numero == idpedido)
                        {
                            ped.Cadete = cad;
                            ped.CambiarEstado(Estado.EnCurso);
                        }
                    }
                }
            }
        }

        public int JornalCobrar(int idcadete)
        {
            return PedidosEnviados(idcadete) * 500;
        }

        public int ToTalPedidos(int idcadete)
        {
            var pedidosEnviados = from ped in listadoPedidos
                                  where ped.Cadete.Id == idcadete
                                  select ped;
            return pedidosEnviados.Count();
        }

        public int PedidosEnviados(int idcadete)
        {

            var pedidosFinalizados = from ped in listadoPedidos
                                     where ped.EstadoPedido == Estado.Finalizado && ped.Cadete.Id == idcadete
                                     select ped;
            return pedidosFinalizados.Count();
        }

        
        
    }
}