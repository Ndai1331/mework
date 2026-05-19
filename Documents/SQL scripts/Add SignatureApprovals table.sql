-- Bảng [SignatureApprovals]
CREATE TABLE [SignatureApprovals] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [Code] NVARCHAR(20) NOT NULL,
    [Name] NVARCHAR(250) NOT NULL,
    [SignGroupId] INT,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Desc] NVARCHAR(MAX),
    [ApprovalDate] DATETIME NOT NULL,
    [PreferredDate] DATETIME,
    [SignedDate] DATETIME,
    [MainContent] NVARCHAR(MAX),
    [ApprovalProcess] INT NOT NULL,
    [Status] INT NOT NULL,
    [IsDelete] BIT NOT NULL,
    [IsEdit] BIT NOT NULL,
    [FileName] NVARCHAR(250),
    [Extentions] NVARCHAR(50),
    [AbsolutePath] NVARCHAR(MAX),
    [URL] NVARCHAR(MAX),
    [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [ModifiedDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [CreatedBy] UNIQUEIDENTIFIER,
    [ModifiedBy] UNIQUEIDENTIFIER,
    FOREIGN KEY ([SignGroupId]) REFERENCES [SignGroups]([Id]),
    FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]),
    FOREIGN KEY ([CreatedBy]) REFERENCES [Users]([Id]),
    FOREIGN KEY ([ModifiedBy]) REFERENCES [Users]([Id])
);

-- Bảng [ApprovalDiscussions]
CREATE TABLE [ApprovalDiscussions] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [ApprovalId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Comment] NVARCHAR(MAX),
    [CommentDate] DATETIME NOT NULL,
    [IsDelete] BIT NOT NULL,
    FOREIGN KEY ([ApprovalId]) REFERENCES [SignatureApprovals]([Id]),
    FOREIGN KEY ([UserId]) REFERENCES [Users]([Id])
);

-- Bảng [SignatureApprovalAttaches]
CREATE TABLE [SignatureApprovalAttaches] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [ApprovalId] UNIQUEIDENTIFIER NOT NULL,
    [FileName] NVARCHAR(MAX),
    [Extentions] NVARCHAR(MAX),
    [AbsolutePath] NVARCHAR(MAX),
    [URL] NVARCHAR(MAX),
    FOREIGN KEY ([ApprovalId]) REFERENCES [SignatureApprovals]([Id])
);

-- Bảng [SignatureApprovalDepartments]
CREATE TABLE [SignatureApprovalDepartments] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [ApprovalId] UNIQUEIDENTIFIER NOT NULL,
    [DepartmentId] UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY ([ApprovalId]) REFERENCES [SignatureApprovals]([Id]),
    FOREIGN KEY ([DepartmentId]) REFERENCES [Departments]([Id])
);

-- Bảng [SignatureApprovalReceivers]
CREATE TABLE [SignatureApprovalReceivers] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [ApprovalId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Type] INT NOT NULL, -- Giả định ReceiverType là một enum được lưu trữ dưới dạng int
    FOREIGN KEY ([ApprovalId]) REFERENCES [SignatureApprovals]([Id]),
    FOREIGN KEY ([UserId]) REFERENCES [Users]([Id])
);

-- Bảng [SignatureApprovalSigners]
CREATE TABLE [SignatureApprovalSigners] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [ApprovalId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [IsDigSign] BIT NOT NULL DEFAULT 0,
    [ApprovalDay] INT NOT NULL DEFAULT 0,
    [ApprovalDeadline] DATETIME NOT NULL,
    [Status] INT NOT NULL, -- Giả định ApproverAction là một enum được lưu trữ dưới dạng int
    [ApprovalDate] DATETIME,
    [Note] NVARCHAR(500),
    FOREIGN KEY ([ApprovalId]) REFERENCES [SignatureApprovals]([Id]),
    FOREIGN KEY ([UserId]) REFERENCES [Users]([Id])
);