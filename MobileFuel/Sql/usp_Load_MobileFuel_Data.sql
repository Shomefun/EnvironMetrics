
INSERT INTO [dbo].[T_MOBILEFUEL_DATA]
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
    [DATE],
    [VEHICLE_CATEGORY],
    [CONSUMPTION_LABEL],
    [VEHICLE_SUB_CATEGORY],
    [FUEL_TYPE],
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
    [DATE_FROM], // TODO
    [DATE_TO], // TODO
    [TOTAL_DAYS_PRORATED], // TODO
    [VEHICLE_MODEL_YEAR],
    [METER_SERIAL_NUMBER],
    [DISTANCE_CONVERTED],
    [UNIT_CONVERTED],
    [DISTANCE_AS_LOADED],
    [UNIT_AS_LOADED],
    [NON_PRORATED_DISTANCE_LOADED],
    [NON_PRORATED_UNIT_LOADED],
    [NON_PRORATED_DISTANCE_CONVERTED],
    [NON_PRORATED_UNIT_CONVERTED],
    [DATE_FROM], // TODO
    [DATE_TO], // TODO
    [TOTAL_DAYS_PRORATED], // TODO
    [COMMENTS],
    [BIOFUEL],
    [PASSENGER_DISTANCE],
    [NUMBER_OF_PASSENGERS],
    [GOODS_VEHICLE_WEIGHT],
    [PERCENTAGE_LADEN],
    [DEPARTURE_DATE],
    [RETURN_DATE],
    [JOURNEY_TYPE],
    [FROM_CITY],
    [TO_CITY],
    [FROM_POSTCODE],
    [TO_POSTCODE],
    [FROM_COUNTRY],
    [TO_COUNTRY],
    [TAG_IDENTIFIER],
[JOURNEY_PURPOSE],
[VEHICLE_IDENTIFIER],
[COST],
[CURRENCY_CONVERTED],
[COST_AS_LOADED],
[CURRENCY_AS_LOADED],
   [EVIDENCE_SOURCE_DOCUMENT],
[MODEL]
    [INSTRUMENT_TYPE],
    [MARKET_BASED_EMISSIONS_FACTOR_CO2],
    [MARKET_BASED_EMISSIONS_CO2E],
    [MARKET_BASED_EMISSIONS_CO2E_UNITS],
    [EF_CO2],
    [TCO2],
    [EMISSION_CO2_UNITS],
    [EF_CH4],
[TCH4],
[EMISSION_CH4_UNITS],
[EF_N20],
[TN20],
[EMISSION_TN2O_UNITS],
    [TCO2E],
    [EMISSION_TCO2E_UNITS],
    [BIOFUEL_EF_CO2],
    [BIOFUEL_EF_TCO2E],
    [EMISSION_BIOFUEL_CO2_UNITS],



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

    inp.MobileFuel_Type             AS [WATER_TYPE],

    c.[ConsumptionLabel] AS [CONSUMPTION_LABEL],

    inp.MobileFuel_Sub_Type AS [WATER_SUB_TYPE],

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

INNER JOIN dbo.Consumption_MobileFuel c
    ON ef.FileId = c.FileId

INNER JOIN dbo.Emission_MobileFuel e
    ON c.FileId = e.FileId
   AND c.RowNumber = e.RowNumber
   AND c.[Date] = e.[Date]

LEFT JOIN
(
    SELECT
        FileId,
        RowNumber,

        MAX(CASE
                WHEN FieldName = 'MobileFuel_Type'
                THEN StringValue
            END) AS MobileFuel_Type,

        MAX(CASE
                WHEN FieldName = 'MobileFuel_Sub_Type'
                THEN StringValue
            END) AS MobileFuel_Sub_Type,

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

    FROM dbo.EnvironmentInput_MobileFuel

    GROUP BY
        FileId,
        RowNumber
) inp
    ON c.FileId = inp.FileId
   AND c.RowNumber = inp.RowNumber

LEFT JOIN dbo.Master_OrganisationView_Abbott_Company_View org
    ON c.NodeReference = org.Reference

WHERE ef.ActivityType = 'MobileFuel';











        