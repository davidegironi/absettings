-- DATABASE

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'abs_set')
BEGIN
CREATE DATABASE [abs_set] ON  PRIMARY 
( NAME = N'abs_set', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL10_50.MSSQLSERVER\MSSQL\DATA\abs_set.mdf' , SIZE = 4096KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB )
 LOG ON 
( NAME = N'abs_set_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL10_50.MSSQLSERVER\MSSQL\DATA\abs_set_log.ldf' , SIZE = 9216KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)
 COLLATE Latin1_General_CI_AS
END;
ALTER DATABASE [abs_set] SET COMPATIBILITY_LEVEL = 100;
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [abs_set].[dbo].[sp_fulltext_database] @action = 'enable'
end;
ALTER DATABASE [abs_set] SET ANSI_NULL_DEFAULT OFF;
ALTER DATABASE [abs_set] SET ANSI_NULLS OFF;
ALTER DATABASE [abs_set] SET ANSI_PADDING OFF;
ALTER DATABASE [abs_set] SET ANSI_WARNINGS OFF;
ALTER DATABASE [abs_set] SET ARITHABORT OFF;
ALTER DATABASE [abs_set] SET AUTO_CLOSE OFF;
ALTER DATABASE [abs_set] SET AUTO_SHRINK OFF;
ALTER DATABASE [abs_set] SET AUTO_UPDATE_STATISTICS ON;
ALTER DATABASE [abs_set] SET CURSOR_CLOSE_ON_COMMIT OFF;
ALTER DATABASE [abs_set] SET CURSOR_DEFAULT  GLOBAL;
ALTER DATABASE [abs_set] SET CONCAT_NULL_YIELDS_NULL OFF;
ALTER DATABASE [abs_set] SET NUMERIC_ROUNDABORT OFF;
ALTER DATABASE [abs_set] SET QUOTED_IDENTIFIER OFF;
ALTER DATABASE [abs_set] SET RECURSIVE_TRIGGERS OFF;
ALTER DATABASE [abs_set] SET  DISABLE_BROKER;
ALTER DATABASE [abs_set] SET AUTO_UPDATE_STATISTICS_ASYNC OFF;
ALTER DATABASE [abs_set] SET DATE_CORRELATION_OPTIMIZATION OFF;
ALTER DATABASE [abs_set] SET TRUSTWORTHY OFF;
ALTER DATABASE [abs_set] SET ALLOW_SNAPSHOT_ISOLATION OFF;
ALTER DATABASE [abs_set] SET PARAMETERIZATION SIMPLE;
ALTER DATABASE [abs_set] SET READ_COMMITTED_SNAPSHOT OFF;
ALTER DATABASE [abs_set] SET HONOR_BROKER_PRIORITY OFF;
ALTER DATABASE [abs_set] SET RECOVERY FULL;
ALTER DATABASE [abs_set] SET  MULTI_USER;
ALTER DATABASE [abs_set] SET PAGE_VERIFY CHECKSUM;
ALTER DATABASE [abs_set] SET DB_CHAINING OFF;
ALTER AUTHORIZATION ON DATABASE::[abs_set] TO [sa];
ALTER DATABASE [abs_set] SET  READ_WRITE;
USE abs_set;
-- TABLES

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[set_applications]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[set_applications](
	[applications_id] [int] IDENTITY(1,1) NOT NULL,
	[applications_name] [varchar](128) COLLATE Latin1_General_CI_AS NOT NULL,
 CONSTRAINT [PK_set_applications] PRIMARY KEY CLUSTERED 
(
	[applications_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END;
ALTER AUTHORIZATION ON [dbo].[set_applications] TO  SCHEMA OWNER;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[set_modules]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[set_modules](
	[modules_id] [int] IDENTITY(1,1) NOT NULL,
	[applications_id] [int] NOT NULL,
	[modules_name] [varchar](128) COLLATE Latin1_General_CI_AS NOT NULL,
 CONSTRAINT [PK_set_modules] PRIMARY KEY CLUSTERED 
(
	[modules_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END;
ALTER AUTHORIZATION ON [dbo].[set_modules] TO  SCHEMA OWNER;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[set_settings]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[set_settings](
	[settings_id] [int] IDENTITY(1,1) NOT NULL,
	[modules_id] [int] NOT NULL,
	[settings_name] [varchar](128) COLLATE Latin1_General_CI_AS NOT NULL,
	[settings_description] [text] COLLATE Latin1_General_CI_AS NULL,
 CONSTRAINT [PK_set_settings] PRIMARY KEY CLUSTERED 
(
	[settings_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END;
ALTER AUTHORIZATION ON [dbo].[set_settings] TO  SCHEMA OWNER;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[set_settingsvalues]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[set_settingsvalues](
	[settingsvalues_id] [int] IDENTITY(1,1) NOT NULL,
	[settings_id] [int] NOT NULL,
	[users_id] [int] NULL,
	[settingsvalues_value] [text] COLLATE Latin1_General_CI_AS NULL,
	[settingsvalues_notes] [text] COLLATE Latin1_General_CI_AS NULL,
	[settingsvalues_logusername] [varchar](256) COLLATE Latin1_General_CI_AS NULL,
 CONSTRAINT [PK_set_settingsvalues] PRIMARY KEY CLUSTERED 
(
	[settingsvalues_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END;
ALTER AUTHORIZATION ON [dbo].[set_settingsvalues] TO  SCHEMA OWNER;
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_set_modules_set_applications]') AND parent_object_id = OBJECT_ID(N'[dbo].[set_modules]'))
ALTER TABLE [dbo].[set_modules]  WITH CHECK ADD  CONSTRAINT [FK_set_modules_set_applications] FOREIGN KEY([applications_id])
REFERENCES [dbo].[set_applications] ([applications_id]);
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_set_modules_set_applications]') AND parent_object_id = OBJECT_ID(N'[dbo].[set_modules]'))
ALTER TABLE [dbo].[set_modules] CHECK CONSTRAINT [FK_set_modules_set_applications];
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_set_settings_set_modules]') AND parent_object_id = OBJECT_ID(N'[dbo].[set_settings]'))
ALTER TABLE [dbo].[set_settings]  WITH CHECK ADD  CONSTRAINT [FK_set_settings_set_modules] FOREIGN KEY([modules_id])
REFERENCES [dbo].[set_modules] ([modules_id]);
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_set_settings_set_modules]') AND parent_object_id = OBJECT_ID(N'[dbo].[set_settings]'))
ALTER TABLE [dbo].[set_settings] CHECK CONSTRAINT [FK_set_settings_set_modules];
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_set_settingsvalues_set_settings]') AND parent_object_id = OBJECT_ID(N'[dbo].[set_settingsvalues]'))
ALTER TABLE [dbo].[set_settingsvalues]  WITH CHECK ADD  CONSTRAINT [FK_set_settingsvalues_set_settings] FOREIGN KEY([settings_id])
REFERENCES [dbo].[set_settings] ([settings_id]);
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_set_settingsvalues_set_settings]') AND parent_object_id = OBJECT_ID(N'[dbo].[set_settingsvalues]'))
ALTER TABLE [dbo].[set_settingsvalues] CHECK CONSTRAINT [FK_set_settingsvalues_set_settings];
