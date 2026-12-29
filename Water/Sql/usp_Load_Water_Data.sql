
INSERT INTO [dbo].[T_WATER_DATA]
(
    [BUSINESS_ENTERPRISE],
    [FACILITY_STATUS],
    [BUSINESS_UNIT],
    [DIVISION],
    [COUNTRY],
    [CITY],
    [SCOPE],
    [NODE_LABEL],
    [NODE],
    [DATASOURCE],
    [ACTIVITY_NAME],
    [ESTIMATION_CATEGORY],
    [WATER_TYPE],
    [CONSUMPTION_LABEL],
    [WATER_SUB_TYPE],
    [REPORT_DATE],
    [CONSUMPTION_CONVERTED_PRORATED],
    [CONSUMPTION_UNITS_CONVERTED_PRORATED],
    [CONSUMPTION_SELECTED_UNITS],
    [SELECTED_UNITS],
    [CONSUMPTION_AMOUNT_AS_LOADED_PRORATED],
    [CONSUMPTION_UNITS_AS_LOADED_PRORATED],
    [NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED],
    [NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED],
    [NON_PRORATED_CONSUMPTION_AMOUNT_CONVERTED],
    [NON_PRORATED_CONSUMPTION_UNITS_CONVERTED],
    [DATE_FROM],
    [DATE_TO],
    [TOTAL_DAYS_PRORATED],
    [COMMENTS],
    [METER_SERIAL_NUMBER],
    [COST_CONVERTED],
    [CURRENCY_CONVERTED],
    [COST_AS_LOADED],
    [CURRENCY_AS_LOADED],
    [TAG_IDENTIFIER],
    [EVIDENCE_SOURCE_DOCUMENT],
    [INSTRUMENT_TYPE],
    [MARKET_BASED_EMISSIONS_FACTOR_CO2],
    [MARKET_BASED_EMISSIONS_CO2E],
    [MARKET_BASED_EMISSIONS_CO2E_UNITS],
    [EF_CO2],
    [TCO2E],
    [EMISSION_UNITS],
    [EMISSIONS_FACTOR_SOURCE],
    [PUBLICATION]
)

   
   SELECT
            'Abbott Laboratories - Root' AS [BUSINESS_ENTERPRISE],

    CASE
        WHEN n.[NodeLabels] LIKE '%Active%' THEN 'Active'
        WHEN n.[NodeLabels] LIKE '%Closed%' THEN 'Closed'
        WHEN n.[NodeLabels] LIKE '%Divested%' THEN 'Divested'
        ELSE NULL
    END AS [FACILITY_STATUS],

    org.[Level_2] AS [BUSINESS_UNIT],
    org.[Level_3] AS [DIVISION],
    n.[Location] AS [COUNTRY],
    n.[City] AS [CITY],

    COALESCE(NULLIF(c.[Scope], ''), ds.[Scope]) AS [SCOPE],

    n.[NodeLabels] AS [NODE_LABEL],
    c.[NodeName] AS [NODE],
    c.[DataSourceName] AS [DATASOURCE],

    ef.[ActivityType] AS [ACTIVITY_NAME],

    c.[EstimationCategory] AS [ESTIMATION_CATEGORY],

    inp.Water_Type             AS [WATER_TYPE],

    c.[ConsumptionLabel] AS [CONSUMPTION_LABEL],

    inp.Water_Sub_Type AS [WATER_SUB_TYPE],

    CAST(c.[Date] AS DATE) AS [REPORT_DATE],

    CASE
        WHEN c.[ConsumptionUnits] = 'litre'
            THEN TRY_CONVERT(DECIMAL(18,6), c.[Consumption]) * 0.001
        WHEN c.[ConsumptionUnits] = 'm3'
            THEN TRY_CONVERT(DECIMAL(18,6), c.[Consumption])
        ELSE TRY_CONVERT(DECIMAL(18,6), c.[Consumption])
    END AS [CONSUMPTION_CONVERTED_PRORATED],

    'm3' AS [CONSUMPTION_UNITS_CONVERTED_PRORATED],

    CASE
        WHEN c.[ConsumptionUnits] = 'litre'
            THEN TRY_CONVERT(DECIMAL(18,6), c.[Consumption]) * 0.001
        WHEN c.[ConsumptionUnits] = 'm3'
            THEN TRY_CONVERT(DECIMAL(18,6), c.[Consumption])
        ELSE TRY_CONVERT(DECIMAL(18,6), c.[Consumption])
    END AS [CONSUMPTION_SELECTED_UNITS],

    'm3' AS [SELECTED_UNITS],

    c.[Consumption] AS [CONSUMPTION_AMOUNT_AS_LOADED_PRORATED],

    c.[ConsumptionUnits] AS [CONSUMPTION_UNITS_AS_LOADED_PRORATED],

    inp.Non_Prorated_Consumption AS [NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED],
    inp.Non_Prorated_Consumption_Units AS [NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED],
    inp.Cost_As_Loaded AS [NON_PRORATED_CONSUMPTION_AMOUNT_CONVERTED],
    inp.Currency_As_Loaded AS [NON_PRORATED_CONSUMPTION_UNITS_CONVERTED],

    CAST(ef.[FromDate] AS DATE) AS [DATE_FROM],

    CAST(ef.[ToDate] AS DATE) AS [DATE_TO],

    DATEDIFF
    (
        DAY,
        ef.[FromDate],
        ef.[ToDate]
    ) + 1 AS [TOTAL_DAYS_PRORATED],

    c.[Comments] AS [COMMENTS],

    c.[MeterSerialNumber] AS [METER_SERIAL_NUMBER],

    c.[Cost] AS [COST_CONVERTED],

    c.[Currency] AS [CURRENCY_CONVERTED],

    inp.[Cost_As_Loaded] AS [COST_AS_LOADED],

  inp.[Currency_As_Loaded] AS [CURRENCY_AS_LOADED],

    NULL AS [TAG_IDENTIFIER],

    c.[EvidenceSourceDocument] AS [EVIDENCE_SOURCE_DOCUMENT],

    c.[InstrumentType] AS [INSTRUMENT_TYPE],

    e.[MarketbasedEmissionsFactorkgCO2units]
        AS [MARKET_BASED_EMISSIONS_FACTOR_CO2],

    e.[MarketbasedEmissionsCO2e]
        AS [MARKET_BASED_EMISSIONS_CO2E],

    e.[MarketbasedEmissionsCO2eunits]
        AS [MARKET_BASED_EMISSIONS_CO2E_UNITS],

    e.[EfCO2]
        AS [EF_CO2],

    NULL
        AS [TCO2E],

    'm3'
        AS [EMISSION_UNITS],

    e.[EmissionsFactorSource]
        AS [EMISSIONS_FACTOR_SOURCE],

    e.[Publication]
        AS [PUBLICATION]

FROM
(
    SELECT DISTINCT *
    FROM dbo.Master_EnvironmentFiles
) ef

LEFT JOIN dbo.Master_Nodes n
    ON ef.NodeId = n.NodeId

LEFT JOIN
(
    SELECT DISTINCT *
    FROM dbo.Master_Datasources
) ds
    ON ef.DatasourceId = ds.DatasourceId

INNER JOIN dbo.Consumption_Water c
    ON ef.FileId = c.FileId

INNER JOIN dbo.Emission_Water e
    ON c.FileId = e.FileId
   AND c.RowNumber = e.RowNumber
   AND c.[Date] = e.[Date]

LEFT JOIN
(
    SELECT
        FileId,
        RowNumber,

        MAX(CASE
                WHEN FieldName = 'Water_Type'
                THEN StringValue
            END) AS Water_Type,

        MAX(CASE
                WHEN FieldName = 'Water_Sub_Type'
                THEN StringValue
            END) AS Water_Sub_Type,

        MAX(CASE
                WHEN FieldName = 'Consumption'
                THEN DecimalValue
            END) AS Non_Prorated_Consumption,

        MAX(CASE
                WHEN FieldName = 'Consumption_Units'
                THEN StringValue
            END) AS Non_Prorated_Consumption_Units,

        MAX(CASE
                WHEN FieldName = 'Cost'
                THEN DecimalValue
            END) AS Cost_As_Loaded,

        MAX(CASE
                WHEN FieldName = 'Cost_Units'
                THEN StringValue
            END) AS Currency_As_Loaded

    FROM dbo.EnvironmentInput_Water

    GROUP BY
        FileId,
        RowNumber
) inp
    ON c.FileId = inp.FileId
   AND c.RowNumber = inp.RowNumber

LEFT JOIN dbo.Master_OrganisationView_Abbott_Company_View org
    ON c.NodeReference = org.Reference

WHERE ef.ActivityType = 'Water';











        