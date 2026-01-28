CREATE TABLE [dbo].[Subjects]
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName NVARCHAR(50) NOT NULL,
    Department NVARCHAR(50),
    Units INT NOT NULL,
);
