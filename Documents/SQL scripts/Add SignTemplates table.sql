-- Tạo bảng SignTemplates
CREATE TABLE SignTemplates (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    Code NVARCHAR(20) NOT NULL,
    Name NVARCHAR(250) NOT NULL,
    Note NVARCHAR(MAX),
    IsActive BIT NOT NULL DEFAULT 1,
    SignGroupId INT,
    ApprovalProcess INT NOT NULL,
    FileName NVARCHAR(250),
    Extentions NVARCHAR(100),
    AbsolutePath NVARCHAR(MAX),
    URL NVARCHAR(MAX),
    IsEdit BIT NOT NULL DEFAULT 0,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    ModifiedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy UNIQUEIDENTIFIER,
    ModifiedBy UNIQUEIDENTIFIER,
    FOREIGN KEY (SignGroupId) REFERENCES SignGroups(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id),
    FOREIGN KEY (ModifiedBy) REFERENCES Users(Id)
);

-- Tạo bảng SignTemplateDepartments
CREATE TABLE SignTemplateDepartments (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    SignTemplateId INT NOT NULL,
    DepartmentId UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (SignTemplateId) REFERENCES SignTemplates(Id),
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);

-- Tạo bảng SignTemplateSigners
CREATE TABLE SignTemplateSigners (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    SignTemplateId INT NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    IsDigital BIT NOT NULL DEFAULT 0,
    Deadline INT NOT NULL DEFAULT 0,
    FOREIGN KEY (SignTemplateId) REFERENCES SignTemplates(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);