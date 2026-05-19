ALTER TABLE DRCARE_DEV.dbo.QuickBookings ADD IdentityNumberOrPassport varchar(30) COLLATE SQL_Latin1_General_CP1_CI_AS NULL;
ALTER TABLE DRCARE_DEV.dbo.QuickBookings ADD YearOfBirth int NULL;
ALTER TABLE DRCARE_DEV.dbo.QuickBookings ADD Gender int NULL;
ALTER TABLE DRCARE_DEV.dbo.QuickBookings ADD Address nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS NULL;
ALTER TABLE DRCARE_DEV.dbo.QuickBookings ADD LogInfomation nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL;
ALTER TABLE DRCARE_DEV.dbo.QuickBookings ADD IpAddress varchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NULL;
