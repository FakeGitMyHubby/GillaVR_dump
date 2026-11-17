namespace UnityEngine.UIElements;

public class InputEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal IMEEvent <.cctor>b__4_0() { }

	}

	[CompilerGenerated]
	private string <previousData>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private string <newData>k__BackingField; //Field offset: 0x70

	protected string newData
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected string previousData
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static InputEvent() { }

	public InputEvent() { }

	public static InputEvent GetPooled(string previousData, string newData) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	protected void set_newData(string value) { }

	[CompilerGenerated]
	protected void set_previousData(string value) { }

}

