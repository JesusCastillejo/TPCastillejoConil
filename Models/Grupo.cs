using System;
using System.Collections.Generic;
using System.Text;

namespace TPCastillejoConil.Models
{
    internal class Grupo
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<Permiso> Permisos { get; set; }

        public Grupo(string codigo, string nombre, string descripcion, List<Permiso> permisos)
        {
            Codigo = codigo;
            Nombre = nombre;
            Descripcion = descripcion;
            Permisos = permisos ?? new List<Permiso>();
        }

        public override string ToString()
        {
            return $"[Grupo] Codigo: {Codigo} | Nombre: {Nombre} | Descripcion: {Descripcion} | Permisos Totales: {Permisos.Count}";
        }
    }
}
