ALTER TABLE dbo.Consumption_MobileFuel
ALTER COLUMN [Date] VARCHAR(50) NULL;

SELECT DISTINCT Comments
FROM Consumption_MobileFuel
WHERE Comments IS NOT NULL
  AND LTRIM(RTRIM(Comments)) <> ''
ORDER BY Comments;

SELECT DISTINCT MeterSerialNumber
FROM Consumption_MobileFuel
WHERE MeterSerialNumber IS NOT NULL
  AND LTRIM(RTRIM(MeterSerialNumber)) <> ''
ORDER BY MeterSerialNumber;

ALTER TABLE dbo.Emission_MobileFuel
ALTER COLUMN [Date] VARCHAR(50) NULL;

TRUNCATE TABLE dbo.Consumption_MobileFuel;

ALTER TABLE dbo.EnvironmentInput_MobileFuel
ALTER COLUMN DateValue VARCHAR(50) NULL;

TRUNCATE TABLE dbo.Master_OrganisationView_Abbott_Company_View;

TRUNCATE TABLE dbo.Master_EnvironmentFiles;

SELECT COUNT(*) FROM EnvironmentInput_MobileFuel;
SELECT COUNT(*) FROM Consumption_MobileFuel;
SELECT COUNT(*) FROM Emission_MobileFuel;
SELECT COUNT(*) FROM Master_EnvironmentFiles;
SELECT COUNT(*) FROM Master_OrganisationView_Abbott_Company_View;

TRUNCATE TABLE dbo.T_WATER_DATA;