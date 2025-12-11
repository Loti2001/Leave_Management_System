ALTER TABLE dbo.Users
DROP CONSTRAINT IF EXISTS FK_Users_Departments_DepartmentId;

ALTER TABLE dbo.Users
ALTER COLUMN DepartmentId INT NULL;

ALTER TABLE dbo.Users
ADD CONSTRAINT FK_Users_Departments_DepartmentId
FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(Id)
ON DELETE SET NULL;