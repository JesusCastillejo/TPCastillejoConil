using System;
using System.Collections.Generic;
using System.Linq;
using TPCastillejoConil.Models;

namespace TPCastillejoConil
{
    class Program
    {
        static List<Permiso> listaPermisos = new List<Permiso>();
        static List<Grupo> listaGrupos = new List<Grupo>();
        static List<Usuario> listaUsuarios = new List<Usuario>();

        static void Main(string[] args)
        {
            Console.Title = "TP - Castillejo y Conil";
            InicializarDatosFicticios();
            MenuPrincipal();
        }

        static void InicializarDatosFicticios()
        {
            var p1 = new Permiso("P001", "Leer", "Acceso de solo lectura.");
            var p2 = new Permiso("P002", "Escribir", "Permite modificar y crear registros.");
            var p3 = new Permiso("P003", "Eliminar", "Permite borrar registros del sistema.");
            listaPermisos.AddRange(new[] { p1, p2, p3 });

            var g1 = new Grupo("G001", "Administradores", "Control total", new List<Permiso> { p1, p2, p3 });
            var g2 = new Grupo("G002", "Operadores", "Solo gestion ordinaria", new List<Permiso> { p1, p2 });
            var g3 = new Grupo("G003", "Auditores", "Solo lectura general", new List<Permiso> { p1 });
            listaGrupos.AddRange(new[] { g1, g2, g3 });

            listaUsuarios.Add(new Usuario("U001", "Jesus", "Castillejo", "73584627", "pass123", "jesus@mail.com", g1, null));
            listaUsuarios.Add(new Usuario("U002", "Valentina", "Conil", "37549373", "valen456", "valentina@mail.com", g2, null));
            listaUsuarios.Add(new Usuario("U003", "Carlos", "Gomez", "35111222", "abc789", "carlos@mail.com", g3, new List<Permiso> { p2 }));
        }

        static void MenuPrincipal()
        {
            string opcion = "";
            while (opcion != "4")
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("            MENU PRINCIPAL           ");
                Console.WriteLine("=====================================");
                Console.WriteLine("1. Gestion de Permisos");
                Console.WriteLine("2. Gestion de Grupos");
                Console.WriteLine("3. Gestion de Usuarios");
                Console.WriteLine("4. Salir de la Aplicacion");
                Console.WriteLine("=====================================");
                Console.Write("Seleccione una opcion: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": MenuEntidad("Permiso"); break;
                    case "2": MenuEntidad("Grupo"); break;
                    case "3": MenuEntidad("Usuario"); break;
                    case "4":
                        Console.WriteLine("\nSaliendo...");
                        break;
                }
            }
        }

        static void MenuEntidad(string entidad)
        {
            string opcion = "";
            while (opcion != "5")
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine($"      GESTION DE {entidad.ToUpper()}S      ");
                Console.WriteLine("=====================================");
                Console.WriteLine("1. Listar existentes");
                Console.WriteLine("2. Alta de nuevo registro");
                Console.WriteLine("3. Modificar registro (Promocion)");
                Console.WriteLine("4. Eliminar registro (Promocion)");
                Console.WriteLine("5. Volver al Menu Principal");
                Console.WriteLine("=====================================");
                Console.Write("Seleccione una opcion: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": Listar(entidad); break;
                    case "2": Alta(entidad); break;
                    case "3": Modificar(entidad); break;
                    case "4": Eliminar(entidad); break;
                }
            }
        }

        static void Listar(string entidad)
        {
            Console.Clear();
            Console.WriteLine($"--- Listado Completo de {entidad}s ---\n");

            if (entidad == "Permiso")
            {
                if (!listaPermisos.Any()) Console.WriteLine("No hay permisos registrados.");
                else listaPermisos.ForEach(p => Console.WriteLine(p.ToString()));
            }
            else if (entidad == "Grupo")
            {
                if (!listaGrupos.Any()) Console.WriteLine("No hay grupos registrados.");
                else
                {
                    foreach (var g in listaGrupos)
                    {
                        Console.WriteLine(g.ToString());
                        Console.WriteLine("   -> Permisos incluidos: " + string.Join(", ", g.Permisos.Select(p => p.Nombre)));
                    }
                }
            }
            else
            {
                if (!listaUsuarios.Any()) Console.WriteLine("No hay usuarios registrados.");
                else listaUsuarios.ForEach(u => Console.WriteLine(u.ToString()));
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar...");
            Console.ReadKey();
        }

        static void Alta(string entidad)
        {
            Console.Clear();
            Console.WriteLine($"--- Alta de {entidad} ---\n");

            Console.Write("Ingrese Codigo (Unico): ");
            string codigo = Console.ReadLine();

            if ((entidad == "Permiso" && listaPermisos.Any(x => x.Codigo == codigo)) ||
                (entidad == "Grupo" && listaGrupos.Any(x => x.Codigo == codigo)) ||
                (entidad == "Usuario" && listaUsuarios.Any(x => x.Codigo == codigo)))
            {
                Console.WriteLine("\nERROR: Ya existe un registro con ese codigo.");
                Console.ReadKey();
                return;
            }

            if (entidad == "Permiso")
            {
                Console.Write("Nombre: "); string nom = Console.ReadLine();
                Console.Write("Descripcion: "); string desc = Console.ReadLine();

                listaPermisos.Add(new Permiso(codigo, nom, desc));
                Console.WriteLine("\nPermiso creado de manera exitosa.");
            }
            else if (entidad == "Grupo")
            {
                Console.Write("Nombre: "); string nom = Console.ReadLine();
                Console.Write("Descripcion: "); string desc = Console.ReadLine();

                List<Permiso> permisosSeleccionados = SeleccionarPermisosConsola();

                listaGrupos.Add(new Grupo(codigo, nom, desc, permisosSeleccionados));
                Console.WriteLine("\nGrupo creado de manera exitosa.");
            }
            else
            {
                Console.Write("Nombre: "); string nom = Console.ReadLine();
                Console.Write("Apellido: "); string ape = Console.ReadLine();
                Console.Write("DNI: "); string dni = Console.ReadLine();
                Console.Write("Password: "); string pass = Console.ReadLine();
                Console.Write("Email: "); string email = Console.ReadLine();

                Console.WriteLine("\nGrupos disponibles:");
                listaGrupos.ForEach(g => Console.WriteLine($" - [{g.Codigo}] {g.Nombre}"));
                Console.Write("Ingrese el codigo del Grupo para el usuario: ");
                string codGrupo = Console.ReadLine();
                Grupo grupoAsignar = listaGrupos.FirstOrDefault(g => g.Codigo == codGrupo);

                if (grupoAsignar == null)
                {
                    Console.WriteLine("\nERROR: Grupo no valido. Alta cancelada.");
                    Console.ReadKey();
                    return;
                }

                Console.Write("¿Desea asignarle permisos especiales ademas de los del grupo? (s/n): ");
                List<Permiso> permisosEsp = null;
                if (Console.ReadLine().ToLower() == "s")
                {
                    permisosEsp = SeleccionarPermisosConsola();
                }

                listaUsuarios.Add(new Usuario(codigo, nom, ape, dni, pass, email, grupoAsignar, permisosEsp));
                Console.WriteLine("\nUsuario creado de manera exitosa.");
            }

            Console.ReadKey();
        }

        static void Modificar(string entidad)
        {
            Console.Clear();
            Console.WriteLine($"--- Modificacion de {entidad} (Requisito Promocion) ---\n");
            Console.Write("Ingrese el Codigo del registro a modificar: ");
            string codigo = Console.ReadLine();

            if (entidad == "Permiso")
            {
                var permiso = listaPermisos.FirstOrDefault(p => p.Codigo == codigo);
                if (permiso == null) { Console.WriteLine("No se encontro el codigo."); Console.ReadKey(); return; }

                Console.WriteLine($"Valores actuales -> Nombre: {permiso.Nombre}, Descripcion: {permiso.Descripcion}");
                Console.Write("Nuevo Nombre (dejar vacio para no cambiar): "); string n = Console.ReadLine();
                Console.Write("Nueva Descripcion (dejar vacio para no cambiar): "); string d = Console.ReadLine();

                if (!string.IsNullOrEmpty(n)) permiso.Nombre = n;
                if (!string.IsNullOrEmpty(d)) permiso.Descripcion = d;
                Console.WriteLine("\nPermiso modificado.");
            }
            else if (entidad == "Grupo")
            {
                var grupo = listaGrupos.FirstOrDefault(g => g.Codigo == codigo);
                if (grupo == null) { Console.WriteLine("No se encontro el codigo."); Console.ReadKey(); return; }

                Console.Write("Nuevo Nombre (dejar vacio para no cambiar): "); string n = Console.ReadLine();
                Console.Write("Nueva Descripcion (dejar vacio para no cambiar): "); string d = Console.ReadLine();

                if (!string.IsNullOrEmpty(n)) grupo.Nombre = n;
                if (!string.IsNullOrEmpty(d)) grupo.Descripcion = d;

                Console.Write("¿Desea reconfigurar la lista de permisos del grupo? (s/n): ");
                if (Console.ReadLine().ToLower() == "s")
                {
                    grupo.Permisos = SeleccionarPermisosConsola();
                }
                Console.WriteLine("\nGrupo modificado.");
            }
            else
            {
                var usuario = listaUsuarios.FirstOrDefault(u => u.Codigo == codigo);
                if (usuario == null) { Console.WriteLine("No se encontro el codigo."); Console.ReadKey(); return; }

                Console.Write("Nuevo Nombre: "); string n = Console.ReadLine();
                Console.Write("Nuevo Apellido: "); string a = Console.ReadLine();
                Console.Write("Nuevo Email: "); string e = Console.ReadLine();

                if (!string.IsNullOrEmpty(n)) usuario.Nombre = n;
                if (!string.IsNullOrEmpty(a)) usuario.Apellido = a;
                if (!string.IsNullOrEmpty(e)) usuario.Email = e;

                Console.Write("¿Desea cambiar el Grupo del usuario? (s/n): ");
                if (Console.ReadLine().ToLower() == "s")
                {
                    listaGrupos.ForEach(g => Console.WriteLine($" - [{g.Codigo}] {g.Nombre}"));
                    Console.Write("Codigo del nuevo Grupo: ");
                    string cg = Console.ReadLine();
                    var nuevoG = listaGrupos.FirstOrDefault(g => g.Codigo == cg);
                    if (nuevoG != null) usuario.GrupoAsignado = nuevoG;
                }
                Console.WriteLine("\nUsuario modificado.");
            }

            Console.ReadKey();
        }

        static void Eliminar(string entidad)
        {
            Console.Clear();
            Console.WriteLine($"--- Eliminar {entidad} (Requisito Promocion) ---\n");
            Console.Write("Ingrese el codigo a eliminar: ");
            string codigo = Console.ReadLine();

            if (entidad == "Permiso")
            {
                bool usadoEnGrupo = listaGrupos.Any(g => g.Permisos.Any(p => p.Codigo == codigo));
                bool usadoEnUsuario = listaUsuarios.Any(u => u.PermisosEspeciales.Any(p => p.Codigo == codigo));

                if (usadoEnGrupo || usadoEnUsuario)
                {
                    Console.WriteLine("\nERROR: No se puede eliminar. El permiso esta siendo usado por un grupo o usuario.");
                }
                else
                {
                    var item = listaPermisos.FirstOrDefault(p => p.Codigo == codigo);
                    if (item != null) { listaPermisos.Remove(item); Console.WriteLine("\nPermiso eliminado con exito."); }
                    else Console.WriteLine("No se encontro el registro.");
                }
            }
            else if (entidad == "Grupo")
            {
                bool usadoEnUsuario = listaUsuarios.Any(u => u.GrupoAsignado != null && u.GrupoAsignado.Codigo == codigo);

                if (usadoEnUsuario)
                {
                    Console.WriteLine("\nERROR: No se puede eliminar. El Grupo tiene usuarios asociados.");
                }
                else
                {
                    var item = listaGrupos.FirstOrDefault(g => g.Codigo == codigo);
                    if (item != null) { listaGrupos.Remove(item); Console.WriteLine("\nGrupo eliminado con exito."); }
                    else Console.WriteLine("No se encontro el registro.");
                }
            }
            else
            {
                var item = listaUsuarios.FirstOrDefault(u => u.Codigo == codigo);
                if (item != null) { listaUsuarios.Remove(item); Console.WriteLine("\nUsuario eliminado."); }
                else Console.WriteLine("No se encontro el registro.");
            }

            Console.ReadKey();
        }

        static List<Permiso> SeleccionarPermisosConsola()
        {
            List<Permiso> seleccionados = new List<Permiso>();
            string op = "s";

            while (op == "s")
            {
                Console.WriteLine("\nPermisos del sistema:");
                listaPermisos.ForEach(p => Console.WriteLine($" [{p.Codigo}] - {p.Nombre}"));
                Console.Write("Ingrese codigo del permiso a anadir: ");
                string cp = Console.ReadLine();

                var perm = listaPermisos.FirstOrDefault(p => p.Codigo == cp);
                if (perm != null && !seleccionados.Contains(perm))
                {
                    seleccionados.Add(perm);
                    Console.WriteLine("Permiso anadido transitoriamente.");
                }
                else Console.WriteLine("Codigo invalido o ya seleccionado.");

                Console.Write("¿Desea anadir otro permiso? (s/n): ");
                op = Console.ReadLine().ToLower();
            }
            return seleccionados;
        }
    }
}