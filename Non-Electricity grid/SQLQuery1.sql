CREATE TABLE dbo.EnvironmentInput_NonGridElectricity_Sample (
    EnvironmentInput_NonGridElectricityId BIGINT IDENTITY(1,1) PRIMARY KEY,
    FileId INT NULL,
    RowNumber INT NULL,
    FieldName VARCHAR(255) NULL,
    StringValue VARCHAR(MAX) NULL,
    DecimalValue DECIMAL(38,10) NULL,
    IntegerValue INT NULL,
    DateValue VARCHAR(50) NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO