CREATE TABLE [dbo].[AssetNodes]
(
	PatchPanelId	VARCHAR(16) NOT NULL,		--PatchPanelId AssetId
	ChildAssetId	VARCHAR(16) NOT NULL,	--Computer,Printer,etc.
	NodeName		VARCHAR(50) NOT NULL
)
