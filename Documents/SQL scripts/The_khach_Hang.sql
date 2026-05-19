
-- DRCARE_DEV.dbo.CardTypes definition
CREATE TABLE CardTypes (
	Id int IDENTITY(1,1) NOT NULL,
	CreatedDate datetime2 NOT NULL,
	ModifiedDate datetime2 NOT NULL,
	CreatedBy uniqueidentifier NULL,
	ModifiedBy uniqueidentifier NULL,
	[No] nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Value decimal(18,2) NOT NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsActive bit NOT NULL,
	IsDeleted bit NOT NULL,
	CONSTRAINT PK_CardTypes PRIMARY KEY (Id)
);
 CREATE NONCLUSTERED INDEX IX_CardTypes_CreatedBy ON dbo.CardTypes (  CreatedBy ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CardTypes_ModifiedBy ON dbo.CardTypes (  ModifiedBy ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


ALTER TABLE DRCARE_DEV.dbo.CardTypes ADD CONSTRAINT FK_CardTypes_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users(Id);
ALTER TABLE DRCARE_DEV.dbo.CardTypes ADD CONSTRAINT FK_CardTypes_Users_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES Users(Id);





-- DRCARE_DEV.dbo.CustomerCards definition

CREATE TABLE CustomerCards (
	Id int IDENTITY(1,1) NOT NULL,
	CreatedDate datetime2 NOT NULL,
	ModifiedDate datetime2 NOT NULL,
	CreatedBy uniqueidentifier NULL,
	CreatedUserId uniqueidentifier NULL,
	ModifiedBy uniqueidentifier NULL,
	ModifiedUserId uniqueidentifier NULL,
	CompanyId int NULL,
	CardTypeId int NULL,
	[No] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Code nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Description nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Value decimal(18,2) NOT NULL,
	Balance decimal(18,2) NULL,
	CardCreatedDate datetime2 NULL,
	CardExpiredDate datetime2 NULL,
	IsActive bit NOT NULL,
	IsDeleted bit NOT NULL,
	UserId uniqueidentifier NULL,
	CONSTRAINT PK_CustomerCards PRIMARY KEY (Id)
);
 CREATE NONCLUSTERED INDEX IX_CustomerCards_CardTypeId ON dbo.CustomerCards (  CardTypeId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCards_CompanyId ON dbo.CustomerCards (  CompanyId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCards_CreatedUserId ON dbo.CustomerCards (  CreatedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCards_ModifiedUserId ON dbo.CustomerCards (  ModifiedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCards_UserId ON dbo.CustomerCards (  UserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DRCARE_DEV.dbo.CustomerCards foreign keys

ALTER TABLE DRCARE_DEV.dbo.CustomerCards ADD CONSTRAINT FK_CustomerCards_CardTypes_CardTypeId FOREIGN KEY (CardTypeId) REFERENCES CardTypes(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCards ADD CONSTRAINT FK_CustomerCards_Companies_CompanyId FOREIGN KEY (CompanyId) REFERENCES Companies(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCards ADD CONSTRAINT FK_CustomerCards_Users_CreatedUserId FOREIGN KEY (CreatedUserId) REFERENCES Users(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCards ADD CONSTRAINT FK_CustomerCards_Users_ModifiedUserId FOREIGN KEY (ModifiedUserId) REFERENCES Users(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCards ADD CONSTRAINT FK_CustomerCards_Users_UserId FOREIGN KEY (UserId) REFERENCES Users(Id);





-- DRCARE_DEV.dbo.CustomerCardDeposits definition


CREATE TABLE CustomerCardDeposits (
	Id int IDENTITY(1,1) NOT NULL,
	CreatedDate datetime2 NOT NULL,
	ModifiedDate datetime2 NOT NULL,
	CreatedBy uniqueidentifier NULL,
	CreatedUserId uniqueidentifier NULL,
	ModifiedBy uniqueidentifier NULL,
	ModifiedUserId uniqueidentifier NULL,
	CustomerCardId int NULL,
	InvoiceNo nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	InvoiceDate datetime2 NULL,
	DepositDate datetime2 NOT NULL,
	DepositeAmount decimal(18,2) NOT NULL,
	DepositName nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CashierName nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Description nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsDeleted bit NOT NULL,
	CONSTRAINT PK_CustomerCardDeposits PRIMARY KEY (Id)
);
 CREATE NONCLUSTERED INDEX IX_CustomerCardDeposits_CreatedUserId ON dbo.CustomerCardDeposits (  CreatedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCardDeposits_CustomerCardId ON dbo.CustomerCardDeposits (  CustomerCardId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCardDeposits_ModifiedUserId ON dbo.CustomerCardDeposits (  ModifiedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DRCARE_DEV.dbo.CustomerCardDeposits foreign keys

ALTER TABLE DRCARE_DEV.dbo.CustomerCardDeposits ADD CONSTRAINT FK_CustomerCardDeposits_CustomerCards_CustomerCardId FOREIGN KEY (CustomerCardId) REFERENCES CustomerCards(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCardDeposits ADD CONSTRAINT FK_CustomerCardDeposits_Users_CreatedUserId FOREIGN KEY (CreatedUserId) REFERENCES Users(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCardDeposits ADD CONSTRAINT FK_CustomerCardDeposits_Users_ModifiedUserId FOREIGN KEY (ModifiedUserId) REFERENCES Users(Id);




-- DRCARE_DEV.dbo.CustomerCardPayments definition

CREATE TABLE CustomerCardPayments (
	Id int IDENTITY(1,1) NOT NULL,
	CreatedDate datetime2 NOT NULL,
	ModifiedDate datetime2 NOT NULL,
	CreatedBy uniqueidentifier NULL,
	CreatedUserId uniqueidentifier NULL,
	ModifiedBy uniqueidentifier NULL,
	ModifiedUserId uniqueidentifier NULL,
	CustomerCardId int NULL,
	InvoiceNo nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	PaymentDate datetime2 NOT NULL,
	PaymentAmount decimal(18,2) NOT NULL,
	CardBalanceAmount decimal(18,2) NOT NULL,
	CashierName nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Description nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	AttachFile nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsDeleted bit NOT NULL,
	PaymentNo nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	CONSTRAINT PK_CustomerCardPayments PRIMARY KEY (Id)
);
 CREATE NONCLUSTERED INDEX IX_CustomerCardPayments_CreatedUserId ON dbo.CustomerCardPayments (  CreatedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCardPayments_CustomerCardId ON dbo.CustomerCardPayments (  CustomerCardId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_CustomerCardPayments_ModifiedUserId ON dbo.CustomerCardPayments (  ModifiedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DRCARE_DEV.dbo.CustomerCardPayments foreign keys

ALTER TABLE DRCARE_DEV.dbo.CustomerCardPayments ADD CONSTRAINT FK_CustomerCardPayments_CustomerCards_CustomerCardId FOREIGN KEY (CustomerCardId) REFERENCES CustomerCards(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCardPayments ADD CONSTRAINT FK_CustomerCardPayments_Users_CreatedUserId FOREIGN KEY (CreatedUserId) REFERENCES Users(Id);
ALTER TABLE DRCARE_DEV.dbo.CustomerCardPayments ADD CONSTRAINT FK_CustomerCardPayments_Users_ModifiedUserId FOREIGN KEY (ModifiedUserId) REFERENCES Users(Id);




-- DRCARE_DEV.dbo.AttachFiles definition


CREATE TABLE AttachFiles (
	Id int IDENTITY(1,1) NOT NULL,
	CreatedDate datetime2 NOT NULL,
	ModifiedDate datetime2 NOT NULL,
	CreatedBy uniqueidentifier NULL,
	CreatedUserId uniqueidentifier NULL,
	ModifiedBy uniqueidentifier NULL,
	ModifiedUserId uniqueidentifier NULL,
	AttachFileType int NOT NULL,
	CardDepositId int NULL,
	CardPaymentId int NULL,
	AttachFileName nvarchar(250) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[File] nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsDeleted bit NOT NULL,
	CONSTRAINT PK_AttachFiles PRIMARY KEY (Id)
);
 CREATE NONCLUSTERED INDEX IX_AttachFiles_CardDepositId ON dbo.AttachFiles (  CardDepositId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_AttachFiles_CardPaymentId ON dbo.AttachFiles (  CardPaymentId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_AttachFiles_CreatedUserId ON dbo.AttachFiles (  CreatedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_AttachFiles_ModifiedUserId ON dbo.AttachFiles (  ModifiedUserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DRCARE_DEV.dbo.AttachFiles foreign keys

ALTER TABLE DRCARE_DEV.dbo.AttachFiles ADD CONSTRAINT FK_AttachFiles_CustomerCardDeposits_CardDepositId FOREIGN KEY (CardDepositId) REFERENCES CustomerCardDeposits(Id);
ALTER TABLE DRCARE_DEV.dbo.AttachFiles ADD CONSTRAINT FK_AttachFiles_CustomerCardPayments_CardPaymentId FOREIGN KEY (CardPaymentId) REFERENCES CustomerCardPayments(Id);
ALTER TABLE DRCARE_DEV.dbo.AttachFiles ADD CONSTRAINT FK_AttachFiles_Users_CreatedUserId FOREIGN KEY (CreatedUserId) REFERENCES Users(Id);
ALTER TABLE DRCARE_DEV.dbo.AttachFiles ADD CONSTRAINT FK_AttachFiles_Users_ModifiedUserId FOREIGN KEY (ModifiedUserId) REFERENCES Users(Id);