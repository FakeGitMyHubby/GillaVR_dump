namespace PlayFab.EconomyModels;

public class FilterOptions : PlayFabBaseModel
{
	public string Filter; //Field offset: 0x10
	public Nullable<bool> IncludeAllItems; //Field offset: 0x18

	public FilterOptions() { }

}

