/* Apply after the four original scripts. Changes only the short-close helper call
   in the installed receipt trigger. Reapply after reinstalling 04_Delivery.sql. */
USE [SolemateKicksDB];
GO
SET NOCOUNT ON;
DECLARE @definition nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID(N'dbo.trg_Deliveries_Received', N'TR'));
DECLARE @original nvarchar(100) = N'EXEC dbo.usp_PurCreatePrCore @Req;';
DECLARE @replacement nvarchar(100) = N'EXEC dbo.usp_PurEnsurePR @Req;';
IF @definition IS NULL OR OBJECT_ID(N'dbo.usp_PurEnsurePR', N'P') IS NULL
    THROW 51080, 'Install the four original scripts before the short-close repair.', 1;
IF CHARINDEX(@original, @definition) = 0 AND CHARINDEX(@replacement, @definition) > 0
    RETURN;
DECLARE @header int = CHARINDEX(N'TRIGGER dbo.trg_Deliveries_Received', @definition);
DECLARE @call int = CHARINDEX(@original, @definition);
IF @header = 0 OR @call = 0 OR CHARINDEX(@original, @definition, @call + LEN(@original)) > 0
    THROW 51081, 'Unexpected receipt trigger definition. Review before applying the repair.', 1;
SET @definition = STUFF(@definition, @call, LEN(@original), @replacement);
SET @definition = N'ALTER ' + SUBSTRING(@definition, @header, LEN(@definition));
EXEC sys.sp_executesql @definition;
GO
