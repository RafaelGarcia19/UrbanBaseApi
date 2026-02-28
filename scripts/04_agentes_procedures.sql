-- =============================================
-- AGENTES: Insertar
-- =============================================
CREATE PROCEDURE bus.sp_agt_insertar
    @agt_nombre NVARCHAR(100),
    @agt_email  NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM bus.agt_agentes WHERE agt_email = @agt_email)
        BEGIN
            RAISERROR('Ya existe un agente registrado con ese email.', 16, 1);
            RETURN;
        END

        INSERT INTO bus.agt_agentes (agt_nombre, agt_email, agt_activo)
        VALUES (@agt_nombre, @agt_email, 1);

        SELECT SCOPE_IDENTITY() AS agt_codigo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- AGENTES: Listar todos (activos e inactivos)
-- =============================================
CREATE PROCEDURE bus.sp_agt_listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        agt_codigo,
        agt_nombre,
        agt_email,
        agt_activo,
        agt_fechacreacion
    FROM bus.agt_agentes WITH (NOLOCK)
    ORDER BY agt_codigo;
END
GO

-- =============================================
-- AGENTES: Obtener por ID
-- =============================================
CREATE PROCEDURE bus.sp_agt_obtener_por_id
    @agt_codigo INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        agt_codigo,
        agt_nombre,
        agt_email,
        agt_activo,
        agt_fechacreacion
    FROM bus.agt_agentes WITH (NOLOCK)
    WHERE agt_codigo = @agt_codigo;
END
GO

-- =============================================
-- AGENTES: Actualizar
-- =============================================
CREATE PROCEDURE bus.sp_agt_actualizar
    @agt_codigo INT,
    @agt_nombre NVARCHAR(100),
    @agt_email  NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM bus.agt_agentes WHERE agt_codigo = @agt_codigo)
        BEGIN
            RAISERROR('El agente especificado no existe.', 16, 1);
            RETURN;
        END

        -- Verificar email duplicado en otro agente
        IF EXISTS (
            SELECT 1 FROM bus.agt_agentes
            WHERE agt_email = @agt_email AND agt_codigo <> @agt_codigo
        )
        BEGIN
            RAISERROR('Ya existe otro agente registrado con ese email.', 16, 1);
            RETURN;
        END

        UPDATE bus.agt_agentes
        SET agt_nombre = @agt_nombre,
            agt_email  = @agt_email
        WHERE agt_codigo = @agt_codigo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- AGENTES: Desactivar (soft-delete)
-- =============================================
CREATE PROCEDURE bus.sp_agt_desactivar
    @agt_codigo INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM bus.agt_agentes WHERE agt_codigo = @agt_codigo)
        BEGIN
            RAISERROR('El agente especificado no existe.', 16, 1);
            RETURN;
        END

        UPDATE bus.agt_agentes
        SET agt_activo = 0
        WHERE agt_codigo = @agt_codigo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
