CREATE PROCEDURE [dbo].[GetAllSUBJECTS]
AS
BEGIN
    SELECT 
        Id,
        SubjectName,
        Department,
        Units
    FROM Subjects;
END
GO
