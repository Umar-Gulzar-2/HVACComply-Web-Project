IF OBJECT_ID('dbo.Companies', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Companies (
        Id NVARCHAR(64) NOT NULL PRIMARY KEY,
        Name NVARCHAR(180) NOT NULL,
        Address NVARCHAR(300) NOT NULL DEFAULT '',
        Phone NVARCHAR(50) NOT NULL DEFAULT '',
        Email NVARCHAR(180) NOT NULL DEFAULT '',
        Ein NVARCHAR(60) NOT NULL DEFAULT '',
        ContactName NVARCHAR(160) NOT NULL DEFAULT '',
        Website NVARCHAR(180) NOT NULL DEFAULT '',
        TechnicianCount INT NOT NULL DEFAULT 0,
        EpaCertifications NVARCHAR(300) NOT NULL DEFAULT ''
    );
END;

IF OBJECT_ID('dbo.Projects', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projects (
        Id NVARCHAR(64) NOT NULL PRIMARY KEY,
        CompanyId NVARCHAR(64) NOT NULL,
        Name NVARCHAR(180) NOT NULL,
        Address NVARCHAR(300) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'active',
        Contact NVARCHAR(180) NOT NULL DEFAULT '',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_Projects_CompanyId ON dbo.Projects(CompanyId, Status);
END;

IF OBJECT_ID('dbo.AcModels', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AcModels (
        Id NVARCHAR(64) NOT NULL PRIMARY KEY,
        CompanyId NVARCHAR(64) NOT NULL,
        Manufacturer NVARCHAR(120) NOT NULL,
        Model NVARCHAR(120) NOT NULL,
        EquipmentType NVARCHAR(80) NOT NULL,
        Capacity NVARCHAR(60) NOT NULL DEFAULT '',
        Status NVARCHAR(20) NOT NULL DEFAULT 'active',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_AcModels_CompanyId ON dbo.AcModels(CompanyId, Status);
END;

IF OBJECT_ID('dbo.AcUnits', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AcUnits (
        Id NVARCHAR(64) NOT NULL PRIMARY KEY,
        UnitNumber NVARCHAR(64) NOT NULL,
        CompanyId NVARCHAR(64) NOT NULL,
        ProjectId NVARCHAR(64) NOT NULL,
        ProjectName NVARCHAR(180) NOT NULL,
        ModelId NVARCHAR(64) NOT NULL,
        Manufacturer NVARCHAR(120) NOT NULL,
        ModelName NVARCHAR(120) NOT NULL,
        EquipmentType NVARCHAR(80) NOT NULL,
        SerialNumber NVARCHAR(120) NOT NULL,
        InstallDate DATE NOT NULL,
        Refrigerant NVARCHAR(40) NOT NULL,
        FullCharge NVARCHAR(60) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'active',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE UNIQUE INDEX UX_AcUnits_Company_UnitNumber ON dbo.AcUnits(CompanyId, UnitNumber);
    CREATE INDEX IX_AcUnits_ProjectId ON dbo.AcUnits(CompanyId, ProjectId, Status);
END;

IF OBJECT_ID('dbo.ServiceRecords', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceRecords (
        Id NVARCHAR(64) NOT NULL PRIMARY KEY,
        CompanyId NVARCHAR(64) NOT NULL,
        ProjectId NVARCHAR(64) NOT NULL,
        UnitNumber NVARCHAR(64) NOT NULL,
        ProjectName NVARCHAR(180) NOT NULL,
        Type NVARCHAR(60) NOT NULL,
        ServiceDate DATE NOT NULL,
        Technician NVARCHAR(160) NOT NULL,
        TechnicianId NVARCHAR(450) NULL,
        WorkPerformed NVARCHAR(MAX) NOT NULL,
        RefrigerantAdded NVARCHAR(80) NOT NULL DEFAULT '0 lbs',
        Notes NVARCHAR(MAX) NOT NULL DEFAULT '',
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_ServiceRecords_CompanyDate ON dbo.ServiceRecords(CompanyId, ServiceDate DESC);
    CREATE INDEX IX_ServiceRecords_Unit ON dbo.ServiceRecords(CompanyId, UnitNumber, ServiceDate DESC);
END;

IF OBJECT_ID('dbo.AttentionCases', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AttentionCases (
        Id NVARCHAR(64) NOT NULL PRIMARY KEY,
        CompanyId NVARCHAR(64) NOT NULL,
        UnitNumber NVARCHAR(64) NOT NULL,
        ProjectName NVARCHAR(180) NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        Reason NVARCHAR(600) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'open',
        Priority NVARCHAR(20) NOT NULL DEFAULT 'medium',
        Created DATE NOT NULL,
        Technician NVARCHAR(160) NOT NULL
    );
    CREATE INDEX IX_AttentionCases_CompanyStatus ON dbo.AttentionCases(CompanyId, Status, Created DESC);
END;
