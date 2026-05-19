CREATE TABLE dbo.QuickBookings
(
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    FullName NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(255) NOT NULL,
    RegisterTime DATETIME NOT NULL,
    DoctorId UNIQUEIDENTIFIER NULL,
    UserId UNIQUEIDENTIFIER NULL,
    ServiceId UNIQUEIDENTIFIER NULL,
    Note NVARCHAR(MAX) NULL,
    ConfirmationNote NVARCHAR(MAX) NULL,
    Status INT NOT NULL,
    IsDelete BIT NOT NULL,
    UserDate UNIQUEIDENTIFIER NULL,
    Campaign NVARCHAR(255) NULL,
    Click NVARCHAR(255) NULL,
    CreatedDate DATETIME NOT NULL,
    ModifiedDate DATETIME NOT NULL,
    CreatedUserId UNIQUEIDENTIFIER NULL,
    ModifiedUserId UNIQUEIDENTIFIER NULL,
);

ALTER TABLE dbo.QuickBookings
ADD CONSTRAINT FK_QuickBookings_Doctor FOREIGN KEY (DoctorId) REFERENCES dbo.Users(Id);

ALTER TABLE dbo.QuickBookings
ADD CONSTRAINT FK_QuickBookings_Service FOREIGN KEY (ServiceId) REFERENCES dbo.Services(Id);

ALTER TABLE dbo.QuickBookings
ADD CONSTRAINT FK_QuickBookings_UserDate FOREIGN KEY (UserDate) REFERENCES dbo.Users(Id);

ALTER TABLE dbo.QuickBookings
ADD CONSTRAINT FK_QuickBookings_CreatedUserId FOREIGN KEY (CreatedUserId) REFERENCES dbo.Users(Id);

ALTER TABLE dbo.QuickBookings
ADD CONSTRAINT FK_QuickBookings_ModifiedUserId FOREIGN KEY (ModifiedUserId) REFERENCES dbo.Users(Id);


ALTER TABLE dbo.QuickBookings
ADD CONSTRAINT FK_QuickBookings_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id);




ALTER TABLE DRCARE_DEV.dbo.AppConfigs ADD UrlChatSocket varchar(255) NULL;
