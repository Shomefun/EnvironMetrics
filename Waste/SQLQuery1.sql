CREATE TABLE [dbo].[EnvironmentEmission_Waste_New]
(
    [fileId] NVARCHAR(255) NULL,
    [rowNumber] INT NULL,
    [nodeId] NVARCHAR(255) NULL,
    [date] DATETIME2 NULL,

    [marketbasedEmissionsCO2e] DECIMAL(18,6) NULL,
    [marketbasedEmissionsCO2eunits] NVARCHAR(100) NULL,

    [efCO2] DECIMAL(18,6) NULL,
    [tCO2] DECIMAL(18,6) NULL,
    [efCH4] DECIMAL(18,6) NULL,
    [tCH4] DECIMAL(18,6) NULL,

    [defraRecycledEFCO2] DECIMAL(18,6) NULL,
    [defraVirginEFCO2] DECIMAL(18,6) NULL,
    [defraRecycledtCO2e] DECIMAL(18,6) NULL,

    [bcAvoidedEFCO2] DECIMAL(18,6) NULL,
    [bcAvoidedtCO2e] DECIMAL(18,6) NULL,

    [bcRecyclingTreatmentEFCO2] DECIMAL(18,6) NULL,
    [bcIncinerationTreatmentEFCO2] DECIMAL(18,6) NULL,
    [bcTreatmenttCO2e] DECIMAL(18,6) NULL,

    [bcVirginEFCO2] DECIMAL(18,6) NULL,
    [bcRecyclingEFCO2] DECIMAL(18,6) NULL,
    [bcRecyclingtCO2e] DECIMAL(18,6) NULL,

    [defraMaterialConsumptionEFCO2] DECIMAL(18,6) NULL,
    [defraMaterialConsumptiontCO2e] DECIMAL(18,6) NULL,

    [totaltCO2e] DECIMAL(18,6) NULL,

    [emissionsFactorSource] NVARCHAR(MAX) NULL,
    [publication] NVARCHAR(500) NULL,
    [siteNameCommercial] NVARCHAR(500) NULL
);