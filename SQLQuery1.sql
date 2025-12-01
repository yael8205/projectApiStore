-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
alter PROCEDURE spaddUser
	-- Add the parameters for the stored procedure here
	@name varchar(50),
	@username varchar(50),
	@email varchar(50),
	@phone varchar(50),
	@newUser int output


AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	insert into users
	(
	name,userName,email,phone

	)
	values(
	@name,@userName,@email,@phone
	)

    -- Insert statements for procedure here
	--SELECT 1

	set @newUser=@@IDENTITY
END
GO

