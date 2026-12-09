using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using SistemaReparaciones.Models;
using static SistemaReparaciones.Data.Database;
namespace SistemaReparaciones.Data
{
    public class UsuarioRepository
    {
        private static Usuario Mapa(SqlDataReader r)
        {
            return new Usuario
            {
                UsuarioID = r.GetInt32(0),
                Nombre = r.GetString(1),
                CorreoElectronico = r.GetString(2),
                Telefono = r.IsDBNull(3) ? null : r.GetString(3)
            };
        }
        public List<Usuario> Listar() { return Database.Listar<Usuario>("sp_Usuarios_Listar", Mapa); }
        public Usuario Obtener(int id) { return Database.Listar<Usuario>("sp_Usuarios_Obtener", Mapa, P("@UsuarioID", id)).FirstOrDefault(); }
        public void Crear(Usuario u) { Ejecutar("sp_Usuarios_Crear", P("@Nombre", u.Nombre), P("@CorreoElectronico", u.CorreoElectronico), P("@Telefono", u.Telefono)); }
        public void Modificar(Usuario u) { Ejecutar("sp_Usuarios_Modificar", P("@UsuarioID", u.UsuarioID), P("@Nombre", u.Nombre), P("@CorreoElectronico", u.CorreoElectronico), P("@Telefono", u.Telefono)); }
        public void Borrar(int id) { Ejecutar("sp_Usuarios_Borrar", P("@UsuarioID", id)); }
    }

    public class EquipoRepository
    {
        private static Equipo Mapa(SqlDataReader r)
        {
            return new Equipo
            {
                EquipoID = r.GetInt32(0),
                TipoEquipo = r.GetString(1),
                Modelo = r.GetString(2),
                UsuarioID = r.GetInt32(3),
                NombreUsuario = r.GetString(4)
            };
        }
        public List<Equipo> Listar() { return Database.Listar<Equipo>("sp_Equipos_Listar", Mapa); }
        public Equipo Obtener(int id) { return Database.Listar<Equipo>("sp_Equipos_Obtener", Mapa, P("@EquipoID", id)).FirstOrDefault(); }
        public void Crear(Equipo e) { Ejecutar("sp_Equipos_Crear", P("@TipoEquipo", e.TipoEquipo), P("@Modelo", e.Modelo), P("@UsuarioID", e.UsuarioID)); }
        public void Modificar(Equipo e) { Ejecutar("sp_Equipos_Modificar", P("@EquipoID", e.EquipoID), P("@TipoEquipo", e.TipoEquipo), P("@Modelo", e.Modelo), P("@UsuarioID", e.UsuarioID)); }
        public void Borrar(int id) { Ejecutar("sp_Equipos_Borrar", P("@EquipoID", id)); }
    }

    public class TecnicoRepository
    {
        private static Tecnico Mapa(SqlDataReader r)
        {
            return new Tecnico
            {
                TecnicoID = r.GetInt32(0),
                Nombre = r.GetString(1),
                Especialidad = r.IsDBNull(2) ? null : r.GetString(2)
            };
        }
        public List<Tecnico> Listar() { return Database.Listar<Tecnico>("sp_Tecnicos_Listar", Mapa); }
        public Tecnico Obtener(int id) { return Database.Listar<Tecnico>("sp_Tecnicos_Obtener", Mapa, P("@TecnicoID", id)).FirstOrDefault(); }
        public void Crear(Tecnico t) { Ejecutar("sp_Tecnicos_Crear", P("@Nombre", t.Nombre), P("@Especialidad", t.Especialidad)); }
        public void Modificar(Tecnico t) { Ejecutar("sp_Tecnicos_Modificar", P("@TecnicoID", t.TecnicoID), P("@Nombre", t.Nombre), P("@Especialidad", t.Especialidad)); }
        public void Borrar(int id) { Ejecutar("sp_Tecnicos_Borrar", P("@TecnicoID", id)); }
    }
}
