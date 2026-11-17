namespace PlayFab.ProgressionModels;

public class StatisticUpdate : PlayFabBaseModel
{
	public List<EntityKey> AggregationTargetEntityKeys; //Field offset: 0x10
	public string Metadata; //Field offset: 0x18
	public string Name; //Field offset: 0x20
	public List<string> Scores; //Field offset: 0x28
	public Nullable<uint> Version; //Field offset: 0x30

	public StatisticUpdate() { }

}

