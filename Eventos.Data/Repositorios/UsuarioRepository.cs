using Eventos.Data.Db;
using Eventos.Data.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Data.Repositorios
{
    public interface IUsuarioRepository
    {
        Usuario ObtenerOCrearUsuario(string email, string nombre);

        List<string> ObtenerAcciones(string email);
    }

    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly EventosContext _db;

        public UsuarioRepository(EventosContext db)
        {
            _db = db;
        }

        public Usuario ObtenerOCrearUsuario(string email, string nombre)
        {
            var usuario = _db.Usuarios
                .FirstOrDefault(u => u.Email == email);

            // Si ya existe, lo devolvemos
            if (usuario != null)
            {
                return usuario;
            }

            // Crear usuario nuevo
            usuario = new Usuario
            {
                Email = email,
                Nombre = nombre,
                FechaAlta = DateTime.Now
            };

            _db.Usuarios.Add(usuario);
            _db.SaveChanges();

            // Buscar el rol Asistente
            var rolAsistente = _db.Roles
                .FirstOrDefault(r => r.Descripcion == "Asistente");

            // Asignar Asistente al usuario nuevo
            if (rolAsistente != null)
            {
                var usuarioRol = new UsuarioRol
                {
                    IdUsuario = usuario.IdPersona,
                    Usuario = usuario,

                    IdRol = rolAsistente.IdRol,
                    Rol = rolAsistente
                };

                _db.UsuariosRoles.Add(usuarioRol);
                _db.SaveChanges();
            }

            return usuario;
        }

        public List<string> ObtenerAcciones(string email)
        {
            try
            {
                var usuario = _db.Usuarios
                    .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.RolesAcciones)
                    .ThenInclude(ra => ra.Accion)
                    .FirstOrDefault(u => u.Email == email);

                if (usuario == null)
                {
                    return new List<string>();
                }

                var acciones = usuario.UsuarioRoles
                    .SelectMany(ur => ur.Rol.RolesAcciones)
                    .Select(ra => ra.Accion.Descripcion)
                    .Distinct()
                    .ToList();

                return acciones;
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }
    }
}