USE [master]
GO
/****** Objeto: Database [GestionTP] Fecha de script: 7/12/2026 20:55:59 ******/
CREATE DATABASE [GestionTP]
 
USE [GestionTP]
GO
/****** Objeto: Table [dbo].[Priorities] Fecha de script: 7/12/2026 20:56:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Priorities](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Priorities] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Projects] Fecha de script: 7/12/2026 20:56:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Projects](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[Description] [nvarchar](150) NULL,
	[StartDate] [datetime] NULL,
	[EstimatedCompletionDate] [datetime] NULL,
	[CreatedAt] [datetime] NOT NULL,
	[StatusId] [int] NOT NULL,
	[ResponsibleUserId] [int] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Roles] Fecha de script: 7/12/2026 20:56:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](200) NOT NULL,
 CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Statuses] Fecha de script: 7/12/2026 20:56:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Statuses](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[ApplicationEntity] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Statuses] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Tasks] Fecha de script: 7/12/2026 20:56:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tasks](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](50) NOT NULL,
	[Description] [nvarchar](150) NULL,
	[CreatedAt] [datetime] NOT NULL,
	[DueDate] [datetime] NULL,
	[ProjectId] [int] NOT NULL,
	[AssignedUserId] [int] NOT NULL,
	[StatusId] [int] NOT NULL,
	[PriorityId] [int] NOT NULL,
 CONSTRAINT [PK_Tasks] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Users] Fecha de script: 7/12/2026 20:56:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](80) NOT NULL,
	[Email] [nvarchar](50) NOT NULL,
	[Password] [nvarchar](500) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
	[Enabled] [bit] NOT NULL,
	[RoleId] [int] NOT NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Priorities] ON 
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (1, N'Bajo')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (2, N'Alta')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (3, N'Media')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (4, N'Baja')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (5, N'Baja')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (6, N'Media')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (7, N'Alta')
GO
INSERT [dbo].[Priorities] ([Id], [Name]) VALUES (8, N'Urgente')
GO
SET IDENTITY_INSERT [dbo].[Priorities] OFF
GO
SET IDENTITY_INSERT [dbo].[Projects] ON 
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (1, N'Sistema de inventario', N'Desarrollo de un sistema para controlar inventarios y productos.', CAST(N'2026-12-01T00:00:00.000' AS DateTime), CAST(N'2027-03-30T00:00:00.000' AS DateTime), CAST(N'2026-12-07T19:43:27.770' AS DateTime), 1, 1, 0)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (2, N'Aplicación de ventas', N'Plataforma para gestionar ventas, clientes y facturación.', CAST(N'2026-12-05T00:00:00.000' AS DateTime), CAST(N'2027-04-15T00:00:00.000' AS DateTime), CAST(N'2026-12-07T19:43:27.770' AS DateTime), 1, 1, 0)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (3, N'Portal de clientes', N'Desarrollo de un portal web para consultas y solicitudes de clientes.', CAST(N'2026-12-07T00:00:00.000' AS DateTime), CAST(N'2027-05-20T00:00:00.000' AS DateTime), CAST(N'2026-12-07T19:43:27.770' AS DateTime), 2, 2, 0)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (4, N'Sistema de recursos humanos', N'Sistema para administrar empleados, permisos y vacaciones.', CAST(N'2026-12-10T00:00:00.000' AS DateTime), CAST(N'2027-06-30T00:00:00.000' AS DateTime), CAST(N'2026-12-07T19:43:27.770' AS DateTime), 1, 1, 0)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (5, N'Aplicación móvil de soporte', N'Aplicación móvil para registrar y dar seguimiento a solicitudes de soporte técnico.', CAST(N'2026-12-12T00:00:00.000' AS DateTime), CAST(N'2027-07-15T00:00:00.000' AS DateTime), CAST(N'2026-12-07T19:43:27.770' AS DateTime), 1, 2, 0)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (6, N'Sistema de gestión de citas médicas', N'Desarrollo de una plataforma web para administrar citas médicas, pacientes y profesionales de salud.', CAST(N'2026-12-08T20:11:00.000' AS DateTime), CAST(N'2026-12-26T20:12:00.000' AS DateTime), CAST(N'2026-12-07T20:12:14.503' AS DateTime), 1, 1, 1)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (7, N'Sistema de gestión de citas médicas', N'Desarrollo de una plataforma web para administrar citas médicas, pacientes y profesionales de salud.', CAST(N'2026-12-11T20:26:00.000' AS DateTime), CAST(N'2027-01-01T20:26:00.000' AS DateTime), CAST(N'2026-12-07T20:26:53.793' AS DateTime), 4, 1, 1)
GO
INSERT [dbo].[Projects] ([Id], [Name], [Description], [StartDate], [EstimatedCompletionDate], [CreatedAt], [StatusId], [ResponsibleUserId], [IsDeleted]) VALUES (8, N'Sistema de gestión de citas médicas', N'Desarrollo de una plataforma web para administrar citas médicas, pacientes y profesionales de salud.', CAST(N'2026-12-17T20:47:00.000' AS DateTime), CAST(N'2027-01-10T20:47:00.000' AS DateTime), CAST(N'2026-12-07T20:47:56.187' AS DateTime), 1, 1, 1)
GO
SET IDENTITY_INSERT [dbo].[Projects] OFF
GO
SET IDENTITY_INSERT [dbo].[Roles] ON 
GO
INSERT [dbo].[Roles] ([Id], [Name], [Description]) VALUES (1, N'Administrador', N'Administra usuarios, roles, proyectos y tareas')
GO
INSERT [dbo].[Roles] ([Id], [Name], [Description]) VALUES (2, N'Tecnico', N'Gestiona las tareas asignadas y actualiza sus avances.')
GO
INSERT [dbo].[Roles] ([Id], [Name], [Description]) VALUES (3, N'Cliente', N'Solicita proyectos y consulta el avance de sus solicitudes.')
GO
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET IDENTITY_INSERT [dbo].[Statuses] ON 
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (1, N'Pendiente', N'Proyecto')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (2, N'En progreso', N'Proyecto')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (3, N'Completada', N'Proyecto')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (4, N'Cancelada', N'Proyecto')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (5, N'Pendiente', N'Tarea')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (6, N'En progreso', N'Tarea')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (7, N'Completada', N'Tarea')
GO
INSERT [dbo].[Statuses] ([Id], [Name], [ApplicationEntity]) VALUES (8, N'Cancelada', N'Tarea')
GO
SET IDENTITY_INSERT [dbo].[Statuses] OFF
GO
SET IDENTITY_INSERT [dbo].[Tasks] ON 
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (1, N'Diseñar base de datos', N'Diseñar las tablas y relaciones de la base de datos del inventario.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2026-12-20T00:00:00.000' AS DateTime), 1, 2, 7, 3)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (2, N'Diseñar interfaz', N'Crear los diseños de las pantallas principales del sistema.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-01-10T00:00:00.000' AS DateTime), 1, 2, 6, 2)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (3, N'Módulo de productos', N'Desarrollar el módulo para registrar, editar y eliminar productos.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-02-10T00:00:00.000' AS DateTime), 1, 2, 5, 4)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (4, N'Pruebas del sistema', N'Realizar pruebas funcionales del sistema de inventario.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-03-15T00:00:00.000' AS DateTime), 1, 1, 5, 8)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (5, N'Diseñar módulo de clientes', N'Crear el módulo de administración de clientes.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2026-12-25T00:00:00.000' AS DateTime), 2, 2, 5, 3)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (6, N'Desarrollar carrito de compras', N'Implementar funcionalidades para agregar y quitar productos del carrito.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-01-30T00:00:00.000' AS DateTime), 2, 2, 5, 2)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (7, N'Implementar facturación', N'Desarrollar el proceso de generación de facturas.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-03-01T00:00:00.000' AS DateTime), 2, 1, 5, 8)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (8, N'Generar reportes de ventas', N'Crear reportes de ventas por fecha y cliente.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-04-01T00:00:00.000' AS DateTime), 2, 2, 5, 4)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (9, N'Diseñar página principal', N'Diseñar la página de inicio del portal de clientes.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2026-12-20T00:00:00.000' AS DateTime), 3, 2, 7, 3)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (10, N'Crear inicio de sesión', N'Implementar autenticación para los clientes.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-01-15T00:00:00.000' AS DateTime), 3, 2, 6, 8)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (11, N'Módulo de solicitudes', N'Permitir a los clientes registrar nuevas solicitudes.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-03-15T00:00:00.000' AS DateTime), 3, 2, 5, 2)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (12, N'Historial de solicitudes', N'Mostrar el historial y estado de las solicitudes registradas.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-04-30T00:00:00.000' AS DateTime), 3, 1, 5, 4)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (13, N'Registro de empleados', N'Implementar el registro y administración de empleados.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-01-15T00:00:00.000' AS DateTime), 4, 2, 5, 3)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (14, N'Módulo de vacaciones', N'Desarrollar la gestión de solicitudes de vacaciones.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-03-01T00:00:00.000' AS DateTime), 4, 2, 5, 2)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (15, N'Gestión de permisos', N'Implementar el registro y aprobación de permisos laborales.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-04-15T00:00:00.000' AS DateTime), 4, 1, 5, 4)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (16, N'Reportes de personal', N'Generar reportes de empleados y ausencias.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-06-01T00:00:00.000' AS DateTime), 4, 2, 5, 8)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (17, N'Diseñar interfaz móvil', N'Crear los diseños de las pantallas de la aplicación móvil.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-01-15T00:00:00.000' AS DateTime), 5, 2, 5, 3)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (18, N'Registro de incidencias', N'Implementar el registro de incidencias desde dispositivos móviles.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-03-01T00:00:00.000' AS DateTime), 5, 2, 5, 8)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (19, N'Notificaciones push', N'Implementar notificaciones para informar sobre cambios en las solicitudes.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-05-15T00:00:00.000' AS DateTime), 5, 2, 5, 2)
GO
INSERT [dbo].[Tasks] ([Id], [Title], [Description], [CreatedAt], [DueDate], [ProjectId], [AssignedUserId], [StatusId], [PriorityId]) VALUES (20, N'Pruebas de aplicación', N'Realizar pruebas de funcionamiento y compatibilidad móvil.', CAST(N'2026-12-07T19:43:27.807' AS DateTime), CAST(N'2027-07-01T00:00:00.000' AS DateTime), 5, 1, 5, 4)
GO
SET IDENTITY_INSERT [dbo].[Tasks] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([Id], [Name], [Email], [Password], [CreatedDate], [Enabled], [RoleId]) VALUES (1, N'Finn Mertens', N'finn@gmail.com', N'AQAAAAIAAYagAAAAEM+kd72l3VBqu8ODombW/hoQQC5nMfOh78gTyjVtAdFn1EaFUvDTpmuJj4ovMG6kcg==', CAST(N'2026-12-07T19:32:08.747' AS DateTime), 1, 1)
GO
INSERT [dbo].[Users] ([Id], [Name], [Email], [Password], [CreatedDate], [Enabled], [RoleId]) VALUES (2, N'Marceline', N'marceline@gmail.com', N'AQAAAAIAAYagAAAAEO6QjEC+0bImhrVNVv48a/ZNr29anTaV60d6HQ5EZV+Vwhfe8nfFqq/V/dA7V4mRIA==', CAST(N'2026-12-07T19:33:16.890' AS DateTime), 1, 3)
GO
INSERT [dbo].[Users] ([Id], [Name], [Email], [Password], [CreatedDate], [Enabled], [RoleId]) VALUES (3, N'Jake', N'jake@gmail.com', N'AQAAAAIAAYagAAAAEEiKyAKFAIpm6GkI7zDzlNsm8Wer4PG/ZvJ+QksPI3SGCr3mOGz/Y/scv+hWVWhrfA==', CAST(N'2026-12-07T19:33:59.413' AS DateTime), 1, 2)
GO
INSERT [dbo].[Users] ([Id], [Name], [Email], [Password], [CreatedDate], [Enabled], [RoleId]) VALUES (4, N'Lady', N'lady@gmail.com', N'AQAAAAIAAYagAAAAEH8McyZW3dbPk01DiU7zxP1HZhNsvWGvWsVJsegLyyeeeXt5HiLeYtHml7JpIYPm4w==', CAST(N'2026-12-07T20:29:46.620' AS DateTime), 1, 2)
GO
INSERT [dbo].[Users] ([Id], [Name], [Email], [Password], [CreatedDate], [Enabled], [RoleId]) VALUES (5, N'Isabel', N'isa@gmail.com', N'AQAAAAIAAYagAAAAEJvupJ4od+7VeRjdpHNDZPGz1LC+/1zl37dPdtQl4b2t+xuX/MAxPUis5cDNv9/khQ==', CAST(N'2026-12-07T20:46:51.740' AS DateTime), 0, 2)
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
ALTER TABLE [dbo].[Projects]  WITH CHECK ADD  CONSTRAINT [FK_Projects_Statuses] FOREIGN KEY([StatusId])
REFERENCES [dbo].[Statuses] ([Id])
GO
ALTER TABLE [dbo].[Projects] CHECK CONSTRAINT [FK_Projects_Statuses]
GO
ALTER TABLE [dbo].[Projects]  WITH CHECK ADD  CONSTRAINT [FK_Projects_Users] FOREIGN KEY([ResponsibleUserId])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Projects] CHECK CONSTRAINT [FK_Projects_Users]
GO
ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_Tasks_Priorities] FOREIGN KEY([PriorityId])
REFERENCES [dbo].[Priorities] ([Id])
GO
ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_Tasks_Priorities]
GO
ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_Tasks_Projects] FOREIGN KEY([ProjectId])
REFERENCES [dbo].[Projects] ([Id])
GO
ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_Tasks_Projects]
GO
ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_Tasks_Statuses] FOREIGN KEY([StatusId])
REFERENCES [dbo].[Statuses] ([Id])
GO
ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_Tasks_Statuses]
GO
ALTER TABLE [dbo].[Tasks]  WITH CHECK ADD  CONSTRAINT [FK_Tasks_Users] FOREIGN KEY([AssignedUserId])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Tasks] CHECK CONSTRAINT [FK_Tasks_Users]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Roles] FOREIGN KEY([RoleId])
REFERENCES [dbo].[Roles] ([Id])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Roles]
GO
USE [master]
GO
ALTER DATABASE [GestionTP] SET  READ_WRITE 
GO
