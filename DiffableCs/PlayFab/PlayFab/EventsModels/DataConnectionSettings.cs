namespace PlayFab.EventsModels;

public class DataConnectionSettings : PlayFabBaseModel
{
	public DataConnectionAzureBlobSettings AzureBlobSettings; //Field offset: 0x10
	public DataConnectionAzureDataExplorerSettings AzureDataExplorerSettings; //Field offset: 0x18
	public DataConnectionFabricKQLSettings AzureFabricKQLSettings; //Field offset: 0x20

	public DataConnectionSettings() { }

}

