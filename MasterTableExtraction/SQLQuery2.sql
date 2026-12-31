SELECT
    c.column_id,
    c.name AS column_name,
    t.name AS data_type,
    c.max_length,
    c.precision,
    c.scale,
    c.is_nullable,
    c.is_identity,
    c.is_computed,
    dc.definition AS default_value
FROM sys.columns AS c
JOIN sys.types AS t
    ON c.user_type_id = t.user_type_id
LEFT JOIN sys.default_constraints AS dc
    ON c.default_object_id = dc.object_id
WHERE c.object_id = OBJECT_ID('dbo.Emission_HeatAndSteam')
ORDER BY c.column_id;