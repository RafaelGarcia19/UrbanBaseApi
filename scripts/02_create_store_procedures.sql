CREATE PROCEDURE bus.sp_pro_insertar
    @pro_titulo NVARCHAR(150),
    @pro_codtip INT,
    @pro_preciobase DECIMAL(18,2),
    @pro_area DECIMAL(18,2),
    @pro_codagt INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Validar que el agente esté activo
    IF NOT EXISTS (SELECT 1
    FROM bus.agt_agentes
    WHERE agt_codigo = @pro_codagt AND agt_activo = 1)
    BEGIN
        RAISERROR('El agente no existe o no se encuentra activo.', 16, 1);
        RETURN;
    END

    -- 2. Validar límite de 20 propiedades por agente
    IF (SELECT COUNT(*)
    FROM bus.pro_propiedades
    WHERE pro_codagt = @pro_codagt) >= 20
    BEGIN
        RAISERROR('El agente ha alcanzado el límite máximo de 20 propiedades asignadas.', 16, 1);
        RETURN;
    END

    INSERT INTO bus.pro_propiedades
        (pro_titulo, pro_codtip, pro_preciobase, pro_area, pro_codagt)
    VALUES
        (@pro_titulo, @pro_codtip, @pro_preciobase, @pro_area, @pro_codagt);

    SELECT SCOPE_IDENTITY() AS pro_codigo;
END
GO

-- =============================================
-- PROPIEDADES: Listar todas
-- =============================================
CREATE PROCEDURE bus.sp_pro_listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.pro_codigo,
        p.pro_titulo,
        t.tip_nombre,
        p.pro_preciobase,
        p.pro_area,
        p.pro_codagt
    FROM bus.pro_propiedades p WITH (NOLOCK)
        INNER JOIN bus.tip_tipos t WITH (NOLOCK) ON p.pro_codtip = t.tip_codigo
    ORDER BY p.pro_codigo;
END
GO

-- =============================================
-- PROPIEDADES: Obtener por ID
-- =============================================
CREATE PROCEDURE bus.sp_pro_obtener_por_id
    @pro_codigo INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.pro_codigo,
        p.pro_titulo,
        t.tip_nombre,
        p.pro_preciobase,
        p.pro_area,
        p.pro_codagt
    FROM bus.pro_propiedades p WITH (NOLOCK)
        INNER JOIN bus.tip_tipos t WITH (NOLOCK) ON p.pro_codtip = t.tip_codigo
    WHERE p.pro_codigo = @pro_codigo;
END
GO

-- =============================================
-- PROPIEDADES: Actualizar
-- =============================================
CREATE PROCEDURE bus.sp_pro_actualizar
    @pro_codigo     INT,
    @pro_titulo     NVARCHAR(150),
    @pro_codtip     INT,
    @pro_preciobase DECIMAL(18,2),
    @pro_area       DECIMAL(18,2),
    @pro_codagt     INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1
    FROM bus.pro_propiedades
    WHERE pro_codigo = @pro_codigo)
        BEGIN
        RAISERROR('La propiedad especificada no existe.', 16, 1);
        RETURN;
    END

        IF NOT EXISTS (SELECT 1
    FROM bus.agt_agentes
    WHERE agt_codigo = @pro_codagt AND agt_activo = 1)
        BEGIN
        RAISERROR('El agente no existe o no se encuentra activo.', 16, 1);
        RETURN;
    END

        -- Excluye la propiedad actual del conteo para evitar falso positivo al reasignar
        IF (SELECT COUNT(*)
    FROM bus.pro_propiedades
    WHERE pro_codagt = @pro_codagt AND pro_codigo <> @pro_codigo) >= 20
        BEGIN
        RAISERROR('El agente ha alcanzado el límite máximo de 20 propiedades asignadas.', 16, 1);
        RETURN;
    END

        UPDATE bus.pro_propiedades
        SET pro_titulo     = @pro_titulo,
            pro_codtip     = @pro_codtip,
            pro_preciobase = @pro_preciobase,
            pro_area       = @pro_area,
            pro_codagt     = @pro_codagt
        WHERE pro_codigo = @pro_codigo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- PROPIEDADES: Eliminar
-- =============================================
CREATE PROCEDURE bus.sp_pro_eliminar
    @pro_codigo INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1
    FROM bus.pro_propiedades
    WHERE pro_codigo = @pro_codigo)
        BEGIN
        RAISERROR('La propiedad especificada no existe.', 16, 1);
        RETURN;
    END

        DELETE FROM bus.pro_propiedades WHERE pro_codigo = @pro_codigo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- REPORTES: Propiedades por tipo (con paginación y filtros)
-- GET /api/v1/reportes/propiedades-por-tipo
-- =============================================
CREATE PROCEDURE rpt.sp_pro_por_tipo
    @TipoPropiedadFiltro NVARCHAR(50) = NULL,
    @Page     INT          = 1,
    @PageSize INT          = 10,
    @SortBy   NVARCHAR(50) = 'pro_titulo',
    @SortDir  NVARCHAR(4)  = 'ASC'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.pro_codigo,
        p.pro_titulo,
        t.tip_nombre,
        p.pro_preciobase,
        p.pro_area,
        p.pro_codagt,
        COUNT(*) OVER() AS totalCount
    FROM bus.pro_propiedades p WITH (NOLOCK)
        INNER JOIN bus.tip_tipos t WITH (NOLOCK) ON p.pro_codtip = t.tip_codigo
    WHERE (@TipoPropiedadFiltro IS NULL OR t.tip_nombre = @TipoPropiedadFiltro)
    ORDER BY
        CASE WHEN @SortDir = 'ASC' AND @SortBy = 'pro_titulo'     THEN p.pro_titulo              END ASC,
        CASE WHEN @SortDir = 'ASC' AND @SortBy = 'pro_preciobase' THEN p.pro_preciobase           END ASC,
        CASE WHEN @SortDir = 'ASC' AND @SortBy = 'pro_area'       THEN p.pro_area                END ASC,
        CASE WHEN @SortDir = 'DESC' AND @SortBy = 'pro_titulo'    THEN p.pro_titulo              END DESC,
        CASE WHEN @SortDir = 'DESC' AND @SortBy = 'pro_preciobase'THEN p.pro_preciobase           END DESC,
        CASE WHEN @SortDir = 'DESC' AND @SortBy = 'pro_area'      THEN p.pro_area                END DESC,
        p.pro_codigo ASC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- =============================================
-- REPORTES: Propiedades mayor precio (con paginación)
-- GET /api/v1/reportes/propiedades-mayor-precio
-- =============================================
CREATE PROCEDURE rpt.sp_pro_mayor_precio
    @Page     INT          = 1,
    @PageSize INT          = 10,
    @SortBy   NVARCHAR(50) = 'pro_preciobase',
    @SortDir  NVARCHAR(4)  = 'DESC'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.pro_codigo,
        p.pro_titulo,
        t.tip_nombre,
        p.pro_preciobase,
        p.pro_area,
        p.pro_codagt,
        COUNT(*) OVER() AS totalCount
    FROM bus.pro_propiedades p WITH (NOLOCK)
        INNER JOIN bus.tip_tipos t WITH (NOLOCK) ON p.pro_codtip = t.tip_codigo
    ORDER BY
        CASE WHEN @SortDir = 'ASC' AND @SortBy = 'pro_preciobase' THEN p.pro_preciobase           END ASC,
        CASE WHEN @SortDir = 'ASC' AND @SortBy = 'pro_titulo'     THEN p.pro_titulo               END ASC,
        CASE WHEN @SortDir = 'ASC' AND @SortBy = 'pro_area'       THEN p.pro_area                END ASC,
        CASE WHEN @SortDir = 'DESC' AND @SortBy = 'pro_preciobase'THEN p.pro_preciobase           END DESC,
        CASE WHEN @SortDir = 'DESC' AND @SortBy = 'pro_titulo'    THEN p.pro_titulo               END DESC,
        CASE WHEN @SortDir = 'DESC' AND @SortBy = 'pro_area'      THEN p.pro_area                END DESC,
        p.pro_codigo ASC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- =============================================
-- SEGURIDAD: Obtener usuario por email (login)
-- =============================================
CREATE PROCEDURE sec.sp_usr_obtener_por_email
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        SELECT
        u.usr_codigo,
        u.usr_email,
        u.usr_passwordhash,
        u.usr_codrol,
        r.rol_nombre
    FROM sec.usr_usuarios u WITH (NOLOCK)
        INNER JOIN sec.rol_roles r WITH (NOLOCK) ON u.usr_codrol = r.rol_codigo
    WHERE u.usr_email = @Email;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- SEGURIDAD: Registrar usuario (usado por dev/register)
-- =============================================
CREATE PROCEDURE sec.sp_usr_registrar
    @Email        NVARCHAR(100),
    @PasswordHash NVARCHAR(MAX),
    @CodigoRol    INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO sec.usr_usuarios
        (usr_email, usr_passwordhash, usr_codrol)
    VALUES
        (@Email, @PasswordHash, @CodigoRol);

        SELECT SCOPE_IDENTITY() AS usr_codigo;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO