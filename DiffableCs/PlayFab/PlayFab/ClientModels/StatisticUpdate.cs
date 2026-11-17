namespace PlayFab.ClientModels;

public class StatisticUpdate : PlayFabBaseModel
{
	public string StatisticName; //Field offset: 0x10
	public int Value; //Field offset: 0x18
	public Nullable<uint> Version; //Field offset: 0x1C

	public StatisticUpdate() { }

}

