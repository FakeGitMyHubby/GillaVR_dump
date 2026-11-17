namespace UnityEngine.UIElements.Experimental;

[EventCategory(3)]
public sealed class PointerDownLinkTagEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PointerOutLinkTagEvent <.cctor>b__0_0() { }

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

	private static PointerDownLinkTagEvent() { }

	public PointerDownLinkTagEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public static PointerDownLinkTagEvent GetPooled(IPointerEvent evt, string linkID, string linkText) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_linkID(string value) { }

	[CompilerGenerated]
	private void set_linkText(string value) { }

}

