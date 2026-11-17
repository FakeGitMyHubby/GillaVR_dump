namespace PlayFab.ClientModels;

public class CatalogItemConsumableInfo : PlayFabBaseModel
{
	public Nullable<uint> UsageCount; //Field offset: 0x10
	public Nullable<uint> UsagePeriod; //Field offset: 0x18
	public string UsagePeriodGroup; //Field offset: 0x20

	public CatalogItemConsumableInfo() { }

}

