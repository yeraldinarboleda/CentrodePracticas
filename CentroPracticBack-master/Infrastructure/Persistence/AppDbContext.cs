using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Postulacion> Postulaciones { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Convocatoria> Convocatorias { get; set; }
        public DbSet<UsuarioProyecto> UsuarioProyectos { get; set; }
        public DbSet<PropuestaProyecto> ProyectosPostulados { get; set; }
        public DbSet<DocumentoUsuario> DocumentacionUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var fk in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
                        {
                            fk.DeleteBehavior = DeleteBehavior.NoAction;
                        }


            // ==== USUARIOS ====
            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Postulaciones)
                .WithOne(p => p.Usuario)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Documentos)
                .WithOne(d => d.Usuario)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.ProyectosPostulados)
                .WithOne(p => p.Usuario)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Rol)
                .HasConversion(
                    v => v.ToString().ToLower(),
                    v => (RolUsuario)Enum.Parse(typeof(RolUsuario), v, true)
            );

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.ContraseñaHash)
                    .HasColumnName("contraseña");

                entity.Property(e => e.InstitucionEducativa)
                    .HasColumnName("institucion_educativa");

                entity.Property(e => e.LugarProcedencia)
                    .HasColumnName("lugar_procedencia");

                entity.Property(e => e.LugarResidencia)
                    .HasColumnName("lugar_residencia");

                entity.Property(e => e.Creado)
                    .HasColumnName("creado_en");

                entity.Property(e => e.Id)
                    .HasColumnName("id_usuario");
            });

            // ==== POSTULACIONES ====
            modelBuilder.Entity<Postulacion>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Postulacion>()
                .HasOne(p => p.Convocatoria)
                .WithMany(c => c.Postulaciones)
                .HasForeignKey(p => p.ConvocatoriaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Postulacion>()
                .Property(p => p.UsuarioId)
                .HasColumnName("id_usuario");

            modelBuilder.Entity<Postulacion>()
                .Property(p => p.ConvocatoriaId)
                .HasColumnName("id_convocatoria");

            modelBuilder.Entity<Postulacion>()
                .ToTable("Postulaciones");

            modelBuilder.Entity<Postulacion>(entity =>
            {
                entity.Property(p => p.Modalidad)
                    .HasColumnName("modalidad");

                entity.Property(p => p.Mensaje)
                    .HasColumnName("mensaje");

                entity.Property(p => p.FechaPostulacion)
                    .HasColumnName("fecha_postulacion");

                entity.Property(p => p.Estado)
                    .HasColumnName("estado");

                entity.Property(p => p.Id)
                    .HasColumnName("id_postulacion");

            });

            // ==== CONVOCATORIAS ====
            modelBuilder.Entity<Convocatoria>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<Convocatoria>()
                .HasOne(c => c.Proyecto)
                .WithMany(p => p.Convocatorias)
                .HasForeignKey(c => c.ProyectoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Convocatoria>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.EnviadaPor);

            modelBuilder.Entity<Convocatoria>()
                .ToTable("Convocatorias");

            modelBuilder.Entity<Convocatoria>(entity =>
            {
                entity.Property(c => c.Descripcion)
                    .HasColumnName("descripcion");

                entity.Property(c => c.Estado)
                    .HasColumnName("estado");

                entity.Property(c => c.FechaFin)
                    .HasColumnName("fecha_fin");

                entity.Property(c => c.FechaInicio)
                    .HasColumnName("fecha_inicio");

                entity.Property(c => c.Id)
                    .HasColumnName("id_convocatoria");
            });

            // ==== PROYECTOS ====
            modelBuilder.Entity<Proyecto>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Proyecto>()
                .HasMany(p => p.UsuariosAsignados)
                .WithOne(up => up.Proyecto)
                .HasForeignKey(up => up.ProyectoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Proyecto>()
                .HasOne(p => p.AprobadoPor)
                .WithMany(u => u.ProyectosAprobados)
                .HasForeignKey(p => p.AprobadoPorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Proyecto>()
                .ToTable("Proyectos");

            modelBuilder.Entity<Proyecto>(entity =>
            {
                entity.Property(p => p.Titulo)
                    .HasColumnName("titulo");

                entity.Property(p => p.Descripcion)
                    .HasColumnName("descripcion");

                entity.Property(p => p.FechaCreacion)
                    .HasColumnName("creado_en");

                entity.Property(p => p.Estado)
                    .HasColumnName("estado");

                entity.Property(p => p.AprobadoEn)
                    .HasColumnName("aprobado_en");

                entity.Property(p => p.AprobadoPorId)
                    .HasColumnName("aprobado_por");

                entity.Property(p => p.Id)
                    .HasColumnName("id_proyecto");
            });

            // ==== USUARIOS_PROYECTOS ====
            modelBuilder.Entity<UsuarioProyecto>()
                .HasKey(up => up.Id);

            modelBuilder.Entity<UsuarioProyecto>()
                .HasOne(up => up.Usuario)
                .WithMany()
                .HasForeignKey(up => up.UsuarioId);

            modelBuilder.Entity<UsuarioProyecto>()
                .HasOne(up => up.Proyecto)
                .WithMany()
                .HasForeignKey(up => up.ProyectoId);

            modelBuilder.Entity<UsuarioProyecto>()
                .Property(up => up.UsuarioId)
                .HasColumnName("id_usuario");

            modelBuilder.Entity<UsuarioProyecto>()
                .ToTable("Usuarios_Proyectos");

            modelBuilder.Entity<UsuarioProyecto>(entity =>
            {
                entity.Property(up => up.Rol)
                    .HasColumnName("rol_en_proyecto");

                entity.Property(up => up.FechaAsignacion)
                    .HasColumnName("fecha_asignacion");

                entity.Property(up => up.Id)
                    .HasColumnName("id_usuario_proyecto");
            });

            // ==== PROYECTOS_POSTULADOS ====
            modelBuilder.Entity<PropuestaProyecto>()
                .HasKey(pp => pp.Id);

            modelBuilder.Entity<PropuestaProyecto>()
                .HasOne(pp => pp.Usuario)
                .WithMany(u => u.ProyectosPostulados)
                .HasForeignKey(pp => pp.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PropuestaProyecto>()
                .Property(p => p.UsuarioId)
                .HasColumnName("id_usuario");

            modelBuilder.Entity<PropuestaProyecto>()
                .ToTable("Proyectos_Postulados");
            
            modelBuilder.Entity<PropuestaProyecto>(entity =>
            {
                entity.Property(pp => pp.Titulo)
                    .HasColumnName("titulo");

                entity.Property(pp => pp.Estado)
                    .HasColumnName("estado");

                entity.Property(pp => pp.Descripcion)
                    .HasColumnName("descripcion");

                entity.Property(pp => pp.FechaEnvio)
                    .HasColumnName("fecha_envio");

                entity.Property(pp => pp.Id)
                    .HasColumnName("id_propuesta");
            });

            // ==== DOCUMENTACION_USUARIOS ====
            modelBuilder.Entity<DocumentoUsuario>()
                .HasKey(d => d.Id);

            modelBuilder.Entity<DocumentoUsuario>()
                .HasOne(d => d.Usuario)
                .WithMany(u => u.Documentos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DocumentoUsuario>()
                .Property(d => d.UsuarioId)
                .HasColumnName("id_usuario");

            modelBuilder.Entity<DocumentoUsuario>()
                .ToTable("Documentacion_Usuarios");
                
            modelBuilder.Entity<DocumentoUsuario>(entity =>
            {
                entity.Property(d => d.NombreArchivo)
                    .HasColumnName("nombre_archivo");

                entity.Property(d => d.TipoDocumento)
                    .HasColumnName("tipo_documento");

                entity.Property(d => d.UrlArchivo)
                    .HasColumnName("url_archivo");

                entity.Property(d => d.FechaSubida)
                    .HasColumnName("fecha_subida");
                
                entity.Property(d => d.EstadoAprobacion)
                    .HasColumnName("estado_aprobacion");

                entity.Property(d => d.Id)
                    .HasColumnName("id_documento");
            });

            modelBuilder.Entity<Postulacion>()
            .HasOne(p => p.Usuario)
            .WithMany(u => u.Postulaciones)
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.NoAction);

                    modelBuilder.Entity<Postulacion>()
                        .HasOne(p => p.Convocatoria)
                        .WithMany(c => c.Postulaciones)
                        .HasForeignKey(p => p.ConvocatoriaId)
                        .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
