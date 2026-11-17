namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class BoolParameter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, int> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <FindParameters>b__10_0(FieldInfo t) { }

	}

	public DisplayType displayType; //Field offset: 0x14

	public BoolParameter(bool value, bool overrideState = null) { }

	public BoolParameter(bool value, DisplayType displayType, bool overrideState = null) { }

}

