-- Non-grid electricity insert, aligned to the Water INSERT ... SELECT structure.
-- Original destination columns and electricity-specific calculations are retained.
-- Review conversion logic and target column types before running.
USE [EnviroMetrics_API]
GO

INSERT INTO [dbo].[T_NON_GRID_ELECTRICITY_DATA_Sample]
           ([Business_Enterprise]
           ,[Facility_Status]
           ,[Business_Unit]
           ,[Division]
           ,[Country]
           ,[City]
           ,[Scope]
           ,[Node_Label]
           ,[Node]
           ,[NodeId]
           ,[FileId]
           ,[RowNumber]
           ,[Data_Source]
           ,[Data_Source_Name]
           ,[Activity_Name]
           ,[Estimation_Category_(Actual/Estimate)]
           ,[Date]
           ,[Electricity_(Non-Grid)_Type]
           ,[Consumption_Label_(Abbott_specific_label)]
           ,[Electricity_Produced_(Converted_Prorated_Amount)]
           ,[Electricity_Produced_Units_(Converted_Prorated_Amount)]
           ,[Electricity_Produced_based_on_Selected_Units]
           ,[Selected_Units]
           ,[Electricity_Produced_(As_Loaded_Prorated)]
           ,[Electricity_Produced_Units_(As_Loaded_Prorated)]
           ,[Non-prorated_Electricity_Produced_(As_Loaded)]
           ,[Non-prorated_Electricity_Produced_Units_(As_Loaded)]
           ,[Non-prorated_Electricity_Produced_(Converted_Amount)]
           ,[Non-prorated_Electricity_Produced_Units_(Converted_Amount)]
           ,[Date_From]
           ,[Date_To]
           ,[Total_Days_Prorated]
           ,[Comments]
           ,[Electricity_Consumed]
           ,[Electricity_Consumed_Units]
           ,[Electricity_Sold]
           ,[Electricity_Sold_Units]
           ,[Sale_Value_for_Electricity]
           ,[Electricity_Sale_Currency]
           ,[Meter_Serial_Number]
           ,[Subsidy_(ROC/FIT)_received?_(CRC_Only)]
           ,[Climate_Change_Levy_(CCL)]
           ,[CRC_Cost]
           ,[Cost]
           ,[Currency_(converted)]
           ,[Cost_(As_Loaded)]
           ,[Currency_(As_Loaded)]
           ,[Tag_Identifier]
           ,[Evidence_Source_Document]
           ,[Instrument_Type]
           ,[Market-Based_Emissions_Factor_CO2_(kgCO2/units)]
           ,[Market-Based_Emissions_(CO2e)]
           ,[Market-Based_Emissions_(CO2e)_units]
           ,[EFCO2_(units:_kg_CO2/unit)]
           ,[tCO2]
           ,[tCO2_Emission_Units]
           ,[EFCH4_(Units_:_kg_CH4_/_unit)]
           ,[tCH4]
           ,[tCH4_Emission_Units]
           ,[EFN2O_(Units:_kg_N2O/unit)]
           ,[tN2O]
           ,[tN2O_Emission_Units]
           ,[tCO2e]
           ,[tCO2e_Emission_Units]
           ,[Biofuel_EFCO2_(Units:_kg_CO2/unit)]
           ,[Biofuel_tCO2e]
           ,[Biofuel_tCO2e_Emission_Units]
           ,[Out_of_Scope_EFCO2_(Units:_kg_CO2/unit)]
           ,[Out_of_Scope_tCO2e]
           ,[Out_of_Scope_tCO2e_Emission_Units]
           ,[Supply_Chain_EFCO2_(Units:_kg_CO2/unit)]
           ,[Supply_Chain_tCO2e]
           ,[Supply_Chain_tCO2e_Emission_Units]
           ,[Biofuel_SC_EFCO2_(Units:_kg_CO2/unit)]
           ,[Biofuel_SC_tCO2e]
           ,[Biofuel_SC_tCO2e_Emission_Units]
           ,[Grand_Total_tCO2e]
           ,[Grand_Total_tCO2e_Emission_Units]
           ,[Emissions_Factor_Source]
           ,[Publication]
           ,[GWP]
           ,[Any_other_Bespoke_Field_added_in_system]
          )

          SELECT
    'Abbott Laboratories - Root' AS [Business_Enterprise],

    CASE
        WHEN n.[NodeLabels] LIKE '%Active%' THEN 'Active'
        WHEN n.[NodeLabels] LIKE '%Closed%' THEN 'Closed'
        WHEN n.[NodeLabels] LIKE '%Divested%' THEN 'Divested'
    END AS [Facility_Status],

    org.[Level_2] AS [Business_Unit],
    org.[Level_3] AS [Division],
    n.[Location] AS [Country],
    n.[City] AS [City],

    COALESCE(NULLIF(CONVERT(VARCHAR(50), c.[Scope]), ''), CONVERT(VARCHAR(50), ds.[Scope]))
        AS [Scope],

    n.[NodeLabels] AS [Node_Label],
    n.[NodeName] AS [Node],
    n.[NodeId] AS [NodeId],
    c.[FileId] AS [FileId],
    c.[RowNumber] AS [RowNumber],

    CONVERT(VARCHAR(200), ds.[DatasourceId]) AS [Data_Source],
    ds.[DataSourceName] AS [Data_Source_Name],
    ef.[ActivityType] AS [Activity_Name],

    c.[EstimationCategory] AS [Estimation_Category_(Actual/Estimate)],

    TRY_CONVERT(DATE, c.[Date]) AS [Date],

    inp.[GridElectricityType] AS [Electricity_(Non-Grid)_Type],

    c.[consumptionLabel] AS [Consumption_Label_(Abbott_specific_label)],

    c.[ElectricityProduced] AS [Electricity_Produced_(Converted_Prorated_Amount)],

    c.[ElectricityProducedUnits] AS [Electricity_Produced_Units_(Converted_Prorated_Amount)],
 
    c.[ElectricityProduced] AS [Electricity_Produced_based_on_Selected_Units],

    -- c.[SelectedUnits]
    CASE
    WHEN c.[ElectricityProducedUnits] IN
         ('kWh')
        THEN 'kWh'

      ELSE c.[ElectricityProducedUnits]
END    AS [Selected_Units],


    CASE
    when inp.CONSUMPTION_UNITS_AS_LOADED_PRORATED = 'MWh' and c.[ElectricityProducedUnits]='kWh' then TRY_CONVERT(DECIMAL(38,10), c.[ElectricityProduced])/1000
    when inp.CONSUMPTION_UNITS_AS_LOADED_PRORATED = 'kWh' and c.[ElectricityProducedUnits]='kWh' then TRY_CONVERT(DECIMAL(38,10), c.[ElectricityProduced])
    
    ELSE Null
   END    AS [Electricity_Produced_(As_Loaded_Prorated)],

    inp.CONSUMPTION_UNITS_AS_LOADED_PRORATED AS [Electricity_Produced_Units_(As_Loaded_Prorated)],

    inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]
        AS [Non-prorated_Electricity_Produced_(As_Loaded)],
------------
    inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED]
        AS [Non-prorated_Electricity_Produced_Units_(As_Loaded)],

    CASE
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'Btu'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 0.0002931
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'MmBtu'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 293.1
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'cubic metre'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 11.02
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'GJ'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 277.78
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'kcal'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 0.0011627
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'KJ'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 0.000277778
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'MJ'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 0.2778
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'MWh'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 1000
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'therm'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 29.30710833
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'TJ'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 277777.77778
        WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'toe'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED]) * 11630
       WHEN inp.[NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED] = 'kWh'
            THEN TRY_CONVERT(DECIMAL(38,10), inp.[NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED])
        ELSE Null
    END AS [Non-prorated_Electricity_Produced_(Converted_Amount)],

    'KWh' AS [Non-prorated_Electricity_Produced_Units_(Converted_Amount)],
------------------------------------------------------------
    TRY_CONVERT(DATE, ef.[FromDate]) AS [Date_From],

    TRY_CONVERT(DATE, ef.[ToDate]) AS [Date_To],

    DATEDIFF(DAY, TRY_CONVERT(DATE, ef.[FromDate]), TRY_CONVERT(DATE, ef.[ToDate])) + 1
        AS [Total_Days_Prorated],

    c.[Comments] AS [Comments],
    
      c.[ElectricityConsumed] AS [Electricity_Consumed],

    c.[ElectricityConsumedUnits] AS [Electricity_Consumed_Units],

    c.[ElectricitySold] AS [Electricity_Sold],

    c.[ElectricitySoldUnits] AS [Electricity_Sold_Units],

    c.[SaleValueForElectricity] AS [Sale_Value_for_Electricity],

    c.[ElectricitySaleCurrency] AS [Electricity_Sale_Currency],

    c.[MeterSerialNumber] AS [Meter_Serial_Number],

    c.[SubsidyROCFITreceivedCRCOnly] AS [Subsidy_(ROC/FIT)_received?_(CRC_Only)],

    c.[ClimateChangeLevyCCL] AS [Climate_Change_Levy_(CCL)],

    c.[CRCCost] AS [CRC_Cost],

    c.[Cost] AS [Cost],

    c.[Currency] AS [Currency_(converted)],

    inp.[Cost_As_Loaded] AS [Cost_(As_Loaded)],

    inp.[Currency_As_Loaded] AS [Currency_(As_Loaded)],

    c.[TagIdentifier] AS [Tag_Identifier],

    c.[EvidenceSourceDocument] AS [Evidence_Source_Document],

    c.[InstrumentType] AS [Instrument_Type],

    TRY_CONVERT(DECIMAL(38,10),
       e.[MarketBasedEmissionsFactorkgCO2Units])
AS [Market-Based_Emissions_Factor_CO2_(kgCO2/units)],

   

    e.[marketbasedEmissionsCO2e] AS [Market-Based_Emissions_(CO2e)],

    e.[marketbasedEmissionsCO2eunits] AS [Market-Based_Emissions_(CO2e)_units],

    e.[EfCO2] AS [EFCO2_(units:_kg_CO2/unit)],

    e.[tCO2] AS [tCO2],

    'Tonne' AS [tCO2_Emission_Units],

    e.[EfCH4] AS [EFCH4_(Units_:_kg_CH4_/_unit)],

    e.[tCH4] AS [tCH4],

    'Tonne' AS [tCH4_Emission_Units],

    e.[EfN2O] AS [EFN2O_(Units:_kg_N2O/unit)],

    e.[tN2O] AS [tN2O],

    'Tonne' AS [tN2O_Emission_Units],

    e.[tCO2e] AS [tCO2e],

    'Tonne' AS [tCO2e_Emission_Units],

    e.[BiofuelEFCO2] AS [Biofuel_EFCO2_(Units:_kg_CO2/unit)],

    e.[BiofueltCO2e] AS [Biofuel_tCO2e],

    'Tonne' AS [Biofuel_tCO2e_Emission_Units],

    e.[OutOfScopeEFCO2] AS [Out_of_Scope_EFCO2_(Units:_kg_CO2/unit)],

    e.[OutOfScopetCO2e] AS [Out_of_Scope_tCO2e],

    'Tonne' AS [Out_of_Scope_tCO2e_Emission_Units],

    e.[supplyChainEFCO2] AS [Supply_Chain_EFCO2_(Units:_kg_CO2/unit)],

    e.[SupplyChaintCO2e] AS [Supply_Chain_tCO2e],

    'Tonne' AS [Supply_Chain_tCO2e_Emission_Units],

    e.[BiofuelSCEFCO2] AS [Biofuel_SC_EFCO2_(Units:_kg_CO2/unit)],

    e.[BiofuelSCtCO2e] AS [Biofuel_SC_tCO2e],

    'Tonne' AS [Biofuel_SC_tCO2e_Emission_Units],

    e.[TotaltCO2e] AS [Grand_Total_tCO2e],

    'Tonne' AS [Grand_Total_tCO2e_Emission_Units],

    e.[EmissionsFactorSource] AS [Emissions_Factor_Source],

    e.[Publication] AS [Publication],

    e.[GWP] AS [GWP],

    NULL AS [Any_other_Bespoke_Field_added_in_system]

    FROM
(
    SELECT
        FileId,
        MAX(NodeId) AS NodeId,
        MAX(DatasourceId) AS DatasourceId,
        MAX(FileName) AS FileName,
        MAX(ActivityType) AS ActivityType,
        MIN(FromDate) AS FromDate,
        MAX(ToDate) AS ToDate
    FROM dbo.Master_EnvironmentFiles
    WHERE ActivityType = 'ElectricityNonGrid'
    GROUP BY FileId
) ef

LEFT JOIN dbo.Master_Nodes n
    ON ef.NodeId = n.NodeId

LEFT JOIN
(
    SELECT DISTINCT *
    FROM dbo.Master_Datasources
) ds
    ON ef.DatasourceId = ds.DatasourceId

INNER JOIN [dbo].[Consumption_NonGridElectricity] c
    ON ef.FileId = c.FileId

INNER JOIN [dbo].[Emission_NonGridElectricity] e
    ON c.FileId = e.[FileId]
   AND c.RowNumber = e.[RowNumber]
 AND TRY_CONVERT(DATE, c.[Date])
       = TRY_CONVERT(DATE, e.[Date])

LEFT JOIN
(
    SELECT
        FileId,
        RowNumber,


       MAX(CASE
                WHEN FieldName = 'Consumption'
                THEN DecimalValue
            END) AS NON_PRORATED_CONSUMPTION_AMOUNT_AS_LOADED,

        MAX(CASE
                WHEN FieldName = 'Consumption_Units'
                THEN StringValue
            END) AS NON_PRORATED_CONSUMPTION_UNITS_AS_LOADED,


           
        MAX(CASE
                WHEN FieldName = 'Consumption_Units'
                THEN StringValue
            END) as CONSUMPTION_UNITS_AS_LOADED_PRORATED,

           MAX(CASE
                WHEN FieldName = 'Energy_Type'
                THEN StringValue
            END) as [GridElectricityType],


        MAX(CASE
                WHEN FieldName = 'Cost'
                THEN DecimalValue
            END) AS Cost_As_Loaded,

        MAX(CASE
                WHEN FieldName = 'Cost_Units'
                THEN StringValue
            END) AS Currency_As_Loaded

    FROM [dbo].[EnvironmentInput_NonGridElectricity]

    GROUP BY
        FileId,
        RowNumber
) inp
    ON c.FileId = inp.FileId
   AND c.RowNumber = inp.RowNumber

LEFT JOIN dbo.Master_OrganisationView_Abbott_Company_View org
    ON c.NodeReference = org.Reference

WHERE ef.ActivityType = 'ElectricityNonGrid';








