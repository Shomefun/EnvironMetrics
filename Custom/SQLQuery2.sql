CREATE TABLE [dbo].[EnvironmentInput_Custom_New] (
    [ID] BIGINT IDENTITY (1, 1) NOT NULL,
    [FileId] BIGINT NULL,
    [RowNumber] INT NULL,
    [FieldName] NVARCHAR (255) NULL,
    [StringValue] NVARCHAR (MAX) NULL,
    [DecimalValue] DECIMAL (28, 10) NULL,
    [IntegerValue] BIGINT NULL,
    [DateValue] VARCHAR (50) NULL,
    CONSTRAINT [PK_EnvironmentInput_Custom_New]
        PRIMARY KEY CLUSTERED ([ID] ASC)
);