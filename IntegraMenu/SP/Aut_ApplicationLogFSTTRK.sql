CREATE PROCEDURE Aut_ApplicationLogFastTrack
(
	@intTipoTrans INT,
	@bitContabilidad BIT=NULL,
	@bitCartera BIT=NULL,
	@bitDepositos BIT=NULL,
	@bitClientes BIT=NULL,
	@bitProveedores BIT=NULL

)
AS
BEGIN
	IF @intTipoTrans = 1 --CONSULTA LOG
	BEGIN
		IF NOT EXISTS (SELECT CodeApp FROM Aut_Application WHERE CodeApp = 9994)
		BEGIN
			SELECT 0,0,0,0,0
		END
		ELSE
		BEGIN
			SELECT ISNULL([Svd],0),ISNULL([Vvd],0),ISNULL([Dv],0),ISNULL([Fud],0),ISNULL([Fb],0) FROM Aut_Application WHERE CodeApp = 9994
		END 		
	END
	ELSE IF @intTipoTrans = 2 --ACTUALIZA LOG
	BEGIN
		IF NOT EXISTS (SELECT CodeApp FROM Aut_Application WHERE CodeApp = 9994)
		BEGIN
			INSERT INTO [dbo].[Aut_Application]([CodeApp],[Name],[Description],[Svd],[Vvd],[Dv],[Fud],[Fb],[Fm])
			VALUES		(9994,'FSTTRK','CONT-CART-DEPO',@bitContabilidad,@bitCartera,@bitDepositos,@bitClientes,@bitProveedores,NULL)
		END
		ELSE
		BEGIN
			UPDATE [dbo].[Aut_Application]
			SET [Svd] = CASE WHEN ([Svd] = 0 OR [Svd] IS NULL) AND @bitContabilidad = 1 THEN @bitContabilidad
							 WHEN [Svd] = 1 AND @bitContabilidad = 0 THEN 1 END,
				[Vvd] = CASE WHEN ([Vvd] = 0 OR [Vvd] IS NULL) AND @bitCartera = 1 THEN @bitCartera 
							 WHEN [Vvd] = 1 AND @bitCartera = 0 THEN 1 END,
				[Dv] =  CASE WHEN ([Dv] = 0 OR [Dv] IS NULL) AND @bitDepositos = 1 THEN @bitDepositos 
							 WHEN [Dv] = 1 AND @bitDepositos = 0 THEN 1 END,
				[Fud] =  CASE WHEN ([Fud] = 0 OR [Fud] IS NULL) AND @bitClientes = 1 THEN @bitClientes 
							 WHEN [Fud] = 1 AND @bitClientes = 0 THEN 1 END,
				[Fb] =  CASE WHEN ([Fb] = 0 OR [Fb] IS NULL) AND @bitProveedores = 1 THEN @bitProveedores 
							 WHEN [Fb] = 1 AND @bitProveedores = 0 THEN 1 END


			WHERE CodeApp = 9994
		END
	END	
END