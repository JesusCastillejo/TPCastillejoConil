using System;
using System.Collections.Generic;
using System.Text;

namespace TPCastillejoConil.Models
{
    internal class Usuario
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public Grupo GrupoAsignado { get; set; }
        public List<Permiso> PermisosEspeciales { get; set; }

        public Usuario(string codigo, string nombre, string apellido, string dni, string password, string email, Grupo grupo, List<Permiso> permisos)
        {
            Codigo = codigo;
            Nombre = nombre;
            Apellido = apellido;
            DNI = dni;
            Password = password;
            Email = email;
            GrupoAsignado = grupo;
            PermisosEspeciales = permisos ?? new List<Permiso>();
        }

        public override string ToString()
        {
            return $"[Usuario] {Apellido}, {Nombre} ({Codigo}) | DNI: {DNI} | Email: {Email} | Password: {Password} | Grupo: {(GrupoAsignado != null ? GrupoAsignado.Nombre : "Ninguno")}";
        }
    }
}
