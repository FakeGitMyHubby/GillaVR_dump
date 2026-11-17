namespace PlayFab.ProgressionModels;

public class EntityStatisticValue : PlayFabBaseModel
{
	public string Metadata; //Field offset: 0x10
	public string Name; //Field offset: 0x18
	public List<string> Scores; //Field offset: 0x20
	public int Version; //Field offset: 0x28

	public EntityStatisticValue() { }

}

