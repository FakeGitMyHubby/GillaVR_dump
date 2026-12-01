namespace UnityEngine.InputSystem.Android.LowLevel;

internal struct AndroidSensorState : IGrouping<string, GillaItem>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AndroidAxis, string> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__8_0(AndroidAxis i) { }

	}

	public static FourCC kFormat; //Field offset: 0x0
	public <data>e__FixedBuffer data; //Field offset: 0x0

	public FourCC format
	{
		 get { } //Length: 88
	}

	private static AndroidSensorState() { }

	public FourCC get_format() { }

	public AndroidSensorState WithData(float[] data) { }

}

