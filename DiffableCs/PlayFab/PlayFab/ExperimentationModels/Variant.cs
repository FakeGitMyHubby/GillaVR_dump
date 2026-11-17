namespace PlayFab.ExperimentationModels;

public class Variant : PlayFabBaseModel
{
	public string Description; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public bool IsControl; //Field offset: 0x20
	public string Name; //Field offset: 0x28
	public string TitleDataOverrideLabel; //Field offset: 0x30
	public uint TrafficPercentage; //Field offset: 0x38
	public List<Variable> Variables; //Field offset: 0x40

	public Variant() { }

}

