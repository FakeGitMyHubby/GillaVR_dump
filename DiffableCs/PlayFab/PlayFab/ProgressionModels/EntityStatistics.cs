namespace PlayFab.ProgressionModels;

public class EntityStatistics : PlayFabBaseModel
{
	public EntityKey EntityKey; //Field offset: 0x10
	public List<EntityStatisticValue> Statistics; //Field offset: 0x18

	public EntityStatistics() { }

}

