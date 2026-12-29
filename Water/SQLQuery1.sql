ALTER TABLE dbo.Consumption_Water
ALTER COLUMN [Date] VARCHAR(50) NULL;

SELECT DISTINCT Comments
FROM Consumption_Water
WHERE Comments IS NOT NULL
  AND LTRIM(RTRIM(Comments)) <> ''
ORDER BY Comments;

SELECT DISTINCT MeterSerialNumber
FROM Consumption_Water
WHERE MeterSerialNumber IS NOT NULL
  AND LTRIM(RTRIM(MeterSerialNumber)) <> ''
ORDER BY MeterSerialNumber;

ALTER TABLE dbo.Emission_Water
ALTER COLUMN [Date] VARCHAR(50) NULL;

TRUNCATE TABLE dbo.Consumption_Water;

ALTER TABLE dbo.EnvironmentInput_Water
ALTER COLUMN DateValue VARCHAR(50) NULL;

TRUNCATE TABLE dbo.Master_OrganisationView_Abbott_Company_View;

TRUNCATE TABLE dbo.Master_EnvironmentFiles;

SELECT COUNT(*) FROM EnvironmentInput_Water;
SELECT COUNT(*) FROM Consumption_Water;
SELECT COUNT(*) FROM Emission_Water;
SELECT COUNT(*) FROM Master_EnvironmentFiles;
SELECT COUNT(*) FROM Master_OrganisationView_Abbott_Company_View;

TRUNCATE TABLE dbo.T_WATER_DATA;