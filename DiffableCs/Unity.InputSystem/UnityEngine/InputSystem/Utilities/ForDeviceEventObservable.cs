namespace UnityEngine.InputSystem.Utilities;

internal class ForDeviceEventObservable : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NamedValue, string> <>9__8_0; //Field offset: 0x8
		public static Func<NameAndParameters, string> <>9__9_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <ToSerializableString>b__9_0(NameAndParameters x) { }

		internal string <ToString>b__8_0(NamedValue x) { }

	}

	private IObservable<InputEventPtr> m_Source; //Field offset: 0x10
	private InputDevice m_Device; //Field offset: 0x18
	private Type m_DeviceType; //Field offset: 0x20

	public ForDeviceEventObservable(IObservable<InputEventPtr> source, Type deviceType, InputDevice device) { }

	public IDisposable Subscribe(IObserver<InputEventPtr> observer) { }

}

