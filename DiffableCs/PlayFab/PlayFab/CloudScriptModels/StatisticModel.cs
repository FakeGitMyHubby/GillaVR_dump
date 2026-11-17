namespace PlayFab.CloudScriptModels;

public class StatisticModel : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public int Value; //Field offset: 0x18
	public int Version; //Field offset: 0x1C

	public StatisticModel() { }

}

