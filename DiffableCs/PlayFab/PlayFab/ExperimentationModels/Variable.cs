namespace PlayFab.ExperimentationModels;

public class Variable : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public string Value; //Field offset: 0x18

	public Variable() { }

}

