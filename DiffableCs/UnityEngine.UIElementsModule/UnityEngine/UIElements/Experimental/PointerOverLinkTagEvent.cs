namespace UnityEngine.UIElements.Experimental;

[EventCategory(4)]
public class PointerOverLinkTagEvent
{
	private struct MatchContext
	{
		public int valueIndex; //Field offset: 0x0
		public int matchedVariableCount; //Field offset: 0x4

	}

	[CompilerGenerated]
	private string <linkID>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private string <linkText>k__BackingField; //Field offset: 0x120

	private string linkID
	{
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private string linkText
	{
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private static PointerOverLinkTagEvent() { }

	public PointerOverLinkTagEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public static PointerOverLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_linkID(string value) { }

	[CompilerGenerated]
	private void set_linkText(string value) { }

}

