CREATE PROCEDURE [dbo].[CreateSubjects]
    @SubjectName NVARCHAR(50),
    @Department NVARCHAR(50),
    @Units INT
AS
BEGIN
    INSERT INTO Subjects (SubjectName, Department, Units)
    VALUES (@SubjectName, @Department, @Units);
END
GO

