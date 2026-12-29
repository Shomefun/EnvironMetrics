CREATE TABLE [dbo].[Master_Nodes_bckup] (
    [NodeId]       INT            NULL,
    [NodeName]     NVARCHAR (100) NULL,
    [StartDate]    VARCHAR (50)   NULL,
    [EndDate]      VARCHAR (50)   NULL,
    [City]         NVARCHAR (100) NULL,
    [Location]     NVARCHAR (100) NULL,
    [Postcode]     NVARCHAR (20)  NULL,
    [NodeLabels]   NVARCHAR (200) NULL,
    [CreatedDate]  DATETIME2 (0)  CONSTRAINT [DF_Nodes_Landing_Master_CreatedDate_bckup] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedDate] DATETIME2 (0)  CONSTRAINT [DF_Nodes_Landing_Master_ModifiedDate_bckup] DEFAULT (sysdatetime()) NOT NULL
);

