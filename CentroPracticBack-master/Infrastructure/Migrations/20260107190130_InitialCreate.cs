using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    id_usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    contraseña = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    lugar_procedencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    lugar_residencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    institucion_educativa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.id_usuario);
                });

            migrationBuilder.CreateTable(
                name: "Documentacion_Usuarios",
                columns: table => new
                {
                    id_documento = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id_usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nombre_archivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tipo_documento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    url_archivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fecha_subida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado_aprobacion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentacion_Usuarios", x => x.id_documento);
                    table.ForeignKey(
                        name: "FK_Documentacion_Usuarios_Usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Proyectos",
                columns: table => new
                {
                    id_proyecto = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    estado = table.Column<int>(type: "int", nullable: false),
                    CreadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false),
                    aprobado_en = table.Column<DateTime>(type: "datetime2", nullable: true),
                    aprobado_por = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proyectos", x => x.id_proyecto);
                    table.ForeignKey(
                        name: "FK_Proyectos_Usuarios_CreadoPorId",
                        column: x => x.CreadoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Proyectos_Usuarios_aprobado_por",
                        column: x => x.aprobado_por,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Proyectos_Postulados",
                columns: table => new
                {
                    id_propuesta = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id_usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fecha_envio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proyectos_Postulados", x => x.id_propuesta);
                    table.ForeignKey(
                        name: "FK_Proyectos_Postulados_Usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Convocatorias",
                columns: table => new
                {
                    id_convocatoria = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProyectoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado = table.Column<int>(type: "int", nullable: false),
                    EnviadaPor = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Convocatorias", x => x.id_convocatoria);
                    table.ForeignKey(
                        name: "FK_Convocatorias_Proyectos_ProyectoId",
                        column: x => x.ProyectoId,
                        principalTable: "Proyectos",
                        principalColumn: "id_proyecto",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Convocatorias_Usuarios_EnviadaPor",
                        column: x => x.EnviadaPor,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario");
                });

            migrationBuilder.CreateTable(
                name: "Usuarios_Proyectos",
                columns: table => new
                {
                    id_usuario_proyecto = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id_usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProyectoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    rol_en_proyecto = table.Column<int>(type: "int", nullable: false),
                    fecha_asignacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProyectoId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios_Proyectos", x => x.id_usuario_proyecto);
                    table.ForeignKey(
                        name: "FK_Usuarios_Proyectos_Proyectos_ProyectoId",
                        column: x => x.ProyectoId,
                        principalTable: "Proyectos",
                        principalColumn: "id_proyecto",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Usuarios_Proyectos_Proyectos_ProyectoId1",
                        column: x => x.ProyectoId1,
                        principalTable: "Proyectos",
                        principalColumn: "id_proyecto");
                    table.ForeignKey(
                        name: "FK_Usuarios_Proyectos_Usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario");
                });

            migrationBuilder.CreateTable(
                name: "Postulaciones",
                columns: table => new
                {
                    id_postulacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id_usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id_convocatoria = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    fecha_postulacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    mensaje = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    modalidad = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Postulaciones", x => x.id_postulacion);
                    table.ForeignKey(
                        name: "FK_Postulaciones_Convocatorias_id_convocatoria",
                        column: x => x.id_convocatoria,
                        principalTable: "Convocatorias",
                        principalColumn: "id_convocatoria");
                    table.ForeignKey(
                        name: "FK_Postulaciones_Usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Usuarios",
                        principalColumn: "id_usuario");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Convocatorias_EnviadaPor",
                table: "Convocatorias",
                column: "EnviadaPor");

            migrationBuilder.CreateIndex(
                name: "IX_Convocatorias_ProyectoId",
                table: "Convocatorias",
                column: "ProyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_Documentacion_Usuarios_id_usuario",
                table: "Documentacion_Usuarios",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Postulaciones_id_convocatoria",
                table: "Postulaciones",
                column: "id_convocatoria");

            migrationBuilder.CreateIndex(
                name: "IX_Postulaciones_id_usuario",
                table: "Postulaciones",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Proyectos_aprobado_por",
                table: "Proyectos",
                column: "aprobado_por");

            migrationBuilder.CreateIndex(
                name: "IX_Proyectos_CreadoPorId",
                table: "Proyectos",
                column: "CreadoPorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proyectos_Postulados_id_usuario",
                table: "Proyectos_Postulados",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Proyectos_id_usuario",
                table: "Usuarios_Proyectos",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Proyectos_ProyectoId",
                table: "Usuarios_Proyectos",
                column: "ProyectoId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Proyectos_ProyectoId1",
                table: "Usuarios_Proyectos",
                column: "ProyectoId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Documentacion_Usuarios");

            migrationBuilder.DropTable(
                name: "Postulaciones");

            migrationBuilder.DropTable(
                name: "Proyectos_Postulados");

            migrationBuilder.DropTable(
                name: "Usuarios_Proyectos");

            migrationBuilder.DropTable(
                name: "Convocatorias");

            migrationBuilder.DropTable(
                name: "Proyectos");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
