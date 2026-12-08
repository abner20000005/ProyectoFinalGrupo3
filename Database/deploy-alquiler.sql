IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [Categorias] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Categorias] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [Clientes] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(120) NOT NULL,
        [Identidad] nvarchar(20) NOT NULL,
        [Telefono] nvarchar(20) NOT NULL,
        [Correo] nvarchar(100) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [Equipos] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [CategoriaId] int NOT NULL,
        [TarifaDiaria] decimal(18,2) NOT NULL,
        [CantidadTotal] int NOT NULL,
        [CantidadDisponible] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Equipos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Equipos_Categorias_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categorias] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [Alquileres] (
        [Id] int NOT NULL IDENTITY,
        [ClienteId] int NOT NULL,
        [FechaEntrega] date NOT NULL,
        [FechaDevolucionPrevista] date NOT NULL,
        [DiasFacturables] int NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [Estado] nvarchar(15) NOT NULL,
        CONSTRAINT [PK_Alquileres] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Alquileres_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [AlquilerDetalles] (
        [Id] int NOT NULL IDENTITY,
        [AlquilerId] int NOT NULL,
        [EquipoId] int NOT NULL,
        [Cantidad] int NOT NULL,
        [TarifaDiaria] decimal(18,2) NOT NULL,
        [Subtotal] decimal(18,2) NOT NULL,
        [CantidadDevuelta] int NOT NULL,
        CONSTRAINT [PK_AlquilerDetalles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AlquilerDetalles_Alquileres_AlquilerId] FOREIGN KEY ([AlquilerId]) REFERENCES [Alquileres] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AlquilerDetalles_Equipos_EquipoId] FOREIGN KEY ([EquipoId]) REFERENCES [Equipos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [Devoluciones] (
        [Id] int NOT NULL IDENTITY,
        [AlquilerId] int NOT NULL,
        [FechaDevolucion] date NOT NULL,
        [TotalCargoRetraso] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Devoluciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Devoluciones_Alquileres_AlquilerId] FOREIGN KEY ([AlquilerId]) REFERENCES [Alquileres] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE TABLE [DevolucionDetalles] (
        [Id] int NOT NULL IDENTITY,
        [DevolucionId] int NOT NULL,
        [AlquilerDetalleId] int NOT NULL,
        [CantidadDevuelta] int NOT NULL,
        [DiasRetraso] int NOT NULL,
        [CargoRetraso] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_DevolucionDetalles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DevolucionDetalles_AlquilerDetalles_AlquilerDetalleId] FOREIGN KEY ([AlquilerDetalleId]) REFERENCES [AlquilerDetalles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DevolucionDetalles_Devoluciones_DevolucionId] FOREIGN KEY ([DevolucionId]) REFERENCES [Devoluciones] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Nombre') AND [object_id] = OBJECT_ID(N'[Categorias]'))
        SET IDENTITY_INSERT [Categorias] ON;
    EXEC(N'INSERT INTO [Categorias] ([Id], [Nombre])
    VALUES (1, N''Cámaras''),
    (2, N''Proyectores''),
    (3, N''Micrófonos''),
    (4, N''Parlantes''),
    (5, N''Accesorios'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Nombre') AND [object_id] = OBJECT_ID(N'[Categorias]'))
        SET IDENTITY_INSERT [Categorias] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AlquilerDetalles_AlquilerId_EquipoId] ON [AlquilerDetalles] ([AlquilerId], [EquipoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE INDEX [IX_AlquilerDetalles_EquipoId] ON [AlquilerDetalles] ([EquipoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE INDEX [IX_Alquileres_ClienteId] ON [Alquileres] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categorias_Nombre] ON [Categorias] ([Nombre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_Identidad] ON [Clientes] ([Identidad]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE INDEX [IX_DevolucionDetalles_AlquilerDetalleId] ON [DevolucionDetalles] ([AlquilerDetalleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE INDEX [IX_DevolucionDetalles_DevolucionId] ON [DevolucionDetalles] ([DevolucionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE INDEX [IX_Devoluciones_AlquilerId] ON [Devoluciones] ([AlquilerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE INDEX [IX_Equipos_CategoriaId] ON [Equipos] ([CategoriaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Equipos_Codigo] ON [Equipos] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128204727_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261128204727_Inicial', N'10.0.14');
END;

COMMIT;
GO

