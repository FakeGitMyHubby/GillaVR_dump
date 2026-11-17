namespace PlayFab.ExperimentationModels;

public class CreateExperimentRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Description; //Field offset: 0x20
	public Nullable<DateTime> EndDate; //Field offset: 0x28
	public string ExclusionGroupId; //Field offset: 0x38
	public Nullable<uint> ExclusionGroupTrafficAllocation; //Field offset: 0x40
	public Nullable<ExperimentType> ExperimentType; //Field offset: 0x48
	public string Name; //Field offset: 0x50
	public string SegmentId; //Field offset: 0x58
	public DateTime StartDate; //Field offset: 0x60
	public List<string> TitlePlayerAccountTestIds; //Field offset: 0x68
	public List<Variant> Variants; //Field offset: 0x70

	public CreateExperimentRequest() { }

}

