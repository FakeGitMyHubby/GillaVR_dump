namespace PlayFab.MultiplayerModels;

public class SetIntersectionRule : PlayFabBaseModel
{
	public QueueRuleAttribute Attribute; //Field offset: 0x10
	public AttributeNotSpecifiedBehavior AttributeNotSpecifiedBehavior; //Field offset: 0x18
	public CustomSetIntersectionRuleExpansion CustomExpansion; //Field offset: 0x20
	public List<string> DefaultAttributeValue; //Field offset: 0x28
	public LinearSetIntersectionRuleExpansion LinearExpansion; //Field offset: 0x30
	public uint MinIntersectionSize; //Field offset: 0x38
	public string Name; //Field offset: 0x40
	public Nullable<uint> SecondsUntilOptional; //Field offset: 0x48
	public double Weight; //Field offset: 0x50

	public SetIntersectionRule() { }

}

