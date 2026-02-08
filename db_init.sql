-- SQL script to create database and tables if you prefer manual setup (SQL Server 2014)
-- Update database name as needed

CREATE DATABASE MvcAppDb;
GO

USE MvcAppDb;
GO

CREATE TABLE States (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

INSERT INTO States (Name) VALUES
('Andhra Pradesh'),('Karnataka'),('Kerala'),('Tamil Nadu'),('Maharashtra'),('Delhi'),('Uttar Pradesh');

CREATE TABLE People (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(256) NOT NULL,
    Mobile NVARCHAR(20) NOT NULL,
    Address NVARCHAR(MAX) NOT NULL,
    Gender NVARCHAR(20) NOT NULL,
    StateId INT NOT NULL FOREIGN KEY REFERENCES States(Id),
    Hobbies NVARCHAR(MAX) NOT NULL
);
