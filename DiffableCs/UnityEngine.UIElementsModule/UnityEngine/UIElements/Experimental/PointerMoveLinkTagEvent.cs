namespace UnityEngine.UIElements.Experimental;

public class PointerMoveLinkTagEvent
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PointerOverLinkTagEvent <.cctor>b__0_0() { }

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

	private static PointerMoveLinkTagEvent() { }

	public PointerMoveLinkTagEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public static PointerMoveLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_linkID(string value) { }

	private void set_linkText(string value) { }

}

