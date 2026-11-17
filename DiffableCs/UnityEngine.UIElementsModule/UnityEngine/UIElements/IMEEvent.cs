namespace UnityEngine.UIElements;

[EventCategory(6)]
internal class IMEEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FocusEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	private string <compositionString>k__BackingField; //Field offset: 0x68

	protected string compositionString
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static IMEEvent() { }

	public IMEEvent() { }

	public static IMEEvent GetPooled(string compositionString) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	protected void set_compositionString(string value) { }

}

