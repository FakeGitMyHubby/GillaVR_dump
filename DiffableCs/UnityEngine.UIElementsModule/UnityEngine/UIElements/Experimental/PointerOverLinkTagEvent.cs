namespace UnityEngine.UIElements.Experimental;

public class PointerOverLinkTagEvent
{
	private struct MatchContext
	{
		public int valueIndex; //Field offset: 0x0
		public int matchedVariableCount; //Field offset: 0x4

	}

	private string <linkID>k__BackingField; //Field offset: 0x118
	private string <linkText>k__BackingField; //Field offset: 0x120

	private string linkID
	{
		 set { } //Length: 16
	}

	private string linkText
	{
		 set { } //Length: 16
	}

	private static PointerOverLinkTagEvent() { }

	public PointerOverLinkTagEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public static PointerOverLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_linkID(string value) { }

	private void set_linkText(string value) { }

}

