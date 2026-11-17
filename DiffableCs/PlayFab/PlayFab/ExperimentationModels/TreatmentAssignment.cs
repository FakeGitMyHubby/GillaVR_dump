namespace PlayFab.ExperimentationModels;

public class TreatmentAssignment : PlayFabBaseModel
{
	public List<Variable> Variables; //Field offset: 0x10
	public List<string> Variants; //Field offset: 0x18

	public TreatmentAssignment() { }

}

