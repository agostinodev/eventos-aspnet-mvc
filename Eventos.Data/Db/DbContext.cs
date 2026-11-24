using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Eventos.Data.Entidades;
using Eventos.Data.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Eventos.Data.Db
{
    public class EventosContext : DbContext
    {
        public EventosContext(DbContextOptions<EventosContext> options) : base(options) 
        { 
        }
        public DbSet<Evento> Eventos => Set<Evento>();

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();

        public DbSet<Rol> Roles => Set<Rol>();

        public DbSet<RolAccion> RolesAcciones => Set<RolAccion>();

        public DbSet<Accion> Acciones => Set<Accion>();
    }
}
