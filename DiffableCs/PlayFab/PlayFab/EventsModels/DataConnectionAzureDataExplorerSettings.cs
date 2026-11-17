namespace PlayFab.EventsModels;

public class DataConnectionAzureDataExplorerSettings : PlayFabBaseModel
{
	public string ClusterUri; //Field offset: 0x10
	public string Database; //Field offset: 0x18
	public string Table; //Field offset: 0x20

	public DataConnectionAzureDataExplorerSettings() { }

}

