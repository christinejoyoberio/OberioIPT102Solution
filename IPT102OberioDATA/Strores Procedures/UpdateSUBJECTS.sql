CREATE PROCEDURE [dbo].[UpdateSubjects]
    @Id INT,
    @SubjectName NVARCHAR(50),
    @Department NVARCHAR(50),
    @Units INT
AS
BEGIN
    UPDATE Subjects
    SET 
        SubjectName = @SubjectName,
        Department = @Department,
        Units = @Units
    WHERE Id = @Id;
END
GO
