ALTER TABLE dbo.UserReviews ALTER COLUMN ReviewerId uniqueidentifier NULL;
ALTER TABLE DRCARE_DEV.dbo.UserReviews DROP CONSTRAINT FK_UserReviews_Users_ReviewerId;
ALTER TABLE DRCARE_DEV.dbo.UserReviews ADD ReviewerFullName nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS NULL;
ALTER TABLE DRCARE_DEV.dbo.UserReviews ADD ReviewDate datetime2(0) NULL;
ALTER TABLE DRCARE_DEV.dbo.UserReviews ADD ReviewerPhone varchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NULL;