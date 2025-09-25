﻿USE dbModVentas
GO
/****** Object:  StoredProcedure [dbo].[sp_DeleteCliente]    Script Date: 18/9/2025 14:09:43 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_DeleteCliente]
    @Id INT
AS
BEGIN
    DELETE FROM Cliente WHERE Id = @Id
END
GO
/****** Object:  StoredProcedure [dbo].[sp_GetClienteById]    Script Date: 18/9/2025 14:09:43 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[sp_GetClienteById]
    @Id INT
AS
BEGIN
    SELECT Id, nombre, dui, correo, telefono, direccion, fecha_venta
    FROM Cliente
    WHERE Id = @Id
END
GO
/****** Object:  StoredProcedure [dbo].[sp_GetClientes]    Script Date: 18/9/2025 14:09:43 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_GetClientes]
AS
BEGIN
    SELECT Id, nombre, dui, correo, telefono, direccion, fecha_venta
    FROM Cliente
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertCliente]    Script Date: 18/9/2025 14:09:43 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertCliente]
    @nombre NVARCHAR(100),
    @dui NVARCHAR(20),
    @correo NVARCHAR(100),
    @telefono NVARCHAR(20),
    @direccion NVARCHAR(200),
    @fecha_venta DATE
AS
BEGIN
    INSERT INTO Cliente (nombre, dui, correo, telefono, direccion, fecha_venta)
    VALUES (@nombre, @dui, @correo, @telefono, @direccion, @fecha_venta)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_UpdateCliente]    Script Date: 18/9/2025 14:09:43 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_UpdateCliente]
    @Id INT,
    @nombre NVARCHAR(100),
    @dui NVARCHAR(20),
    @correo NVARCHAR(100),
    @telefono NVARCHAR(20),
    @direccion NVARCHAR(200),
    @fecha_venta DATE
AS
BEGIN
    UPDATE Cliente
    SET nombre = @nombre,
        dui = @dui,
        correo = @correo,
        telefono = @telefono,
        direccion = @direccion,
        fecha_venta = @fecha_venta
    WHERE id = @Id
END
GO

CREATE PROCEDURE sp_GetAuditoriaCliente
AS
BEGIN
    SELECT id, accion,cliente_id, nombre, fecha, usuario
    FROM auditoriacliente
END
GO

CREATE PROCEDURE sp_GetLogCorreo
AS
BEGIN
    SELECT id, cliente_id, correo_anterior, correo_nuevo, fecha
    FROM logcorreocliente
END
GO