using System;
using System.Collections.Generic;
using System.Text;

namespace TPCastillejoConil.Models
{
    internal class Permiso
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public Permiso(string codigo, string nombre, string descripcion)
        {
            Codigo = codigo;
            Nombre = nombre;
            Descripcion = descripcion;
        }

        public override string ToString()
        {
            return $"[Permiso] Codigo: {Codigo} | Nombre: {Nombre} | Descripcion: {Descripcion}";
        }
    }
}
