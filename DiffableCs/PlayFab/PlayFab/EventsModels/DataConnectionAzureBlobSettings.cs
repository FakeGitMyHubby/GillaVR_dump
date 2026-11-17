namespace PlayFab.EventsModels;

public class DataConnectionAzureBlobSettings : PlayFabBaseModel
{
	public string AccountName; //Field offset: 0x10
	public string ContainerName; //Field offset: 0x18
	public string TenantId; //Field offset: 0x20

	public DataConnectionAzureBlobSettings() { }

}

