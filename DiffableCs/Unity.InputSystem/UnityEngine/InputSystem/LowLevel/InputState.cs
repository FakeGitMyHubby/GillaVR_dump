namespace UnityEngine.InputSystem.LowLevel;

[Extension]
public static class InputState
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public InputUpdateDelegate value; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal void <set_onUpdate>b__0(NativeInputUpdateType updateType, NativeInputEventBuffer* eventBufferPtr) { }

	}


	public static event Action<InputDevice, InputEventPtr> onChange
	{
		 add { } //Length: 108
		 remove { } //Length: 108
	}

	public static double currentTime
	{
		 get { } //Length: 208
	}

	public static InputUpdateType currentUpdateType
	{
		 get { } //Length: 72
	}

	public static uint updateCount
	{
		 get { } //Length: 72
	}

	public static void add_onChange(Action<InputDevice, InputEventPtr> value) { }

	public static void AddChangeMonitor(InputControl control, IInputStateChangeMonitor monitor, long monitorIndex = null, uint groupIndex = null) { }

	public static IInputStateChangeMonitor AddChangeMonitor(InputControl control, Action<InputControl, double, InputEventPtr, long> valueChangeCallback, int monitorIndex = null, Action<InputControl, double, long, int> timerExpiredCallback = null) { }

	public static void AddChangeMonitorTimeout(InputControl control, IInputStateChangeMonitor monitor, double time, long monitorIndex = null, int timerIndex = null) { }

	public static void Change(InputDevice device, InputEventPtr eventPtr, InputUpdateType updateType = null) { }

	public static void Change(InputControl control, TState state, InputUpdateType updateType = null, InputEventPtr eventPtr = null) { }

	public static void Change(InputControl control, ref TState state, InputUpdateType updateType = null, InputEventPtr eventPtr = null) { }

	public static double get_currentTime() { }

	public static InputUpdateType get_currentUpdateType() { }

	public static uint get_updateCount() { }

	[Extension]
	public static bool IsIntegerFormat(FourCC format) { }

	public static void remove_onChange(Action<InputDevice, InputEventPtr> value) { }

	public static void RemoveChangeMonitor(InputControl control, IInputStateChangeMonitor monitor, long monitorIndex = null) { }

	public static void RemoveChangeMonitorTimeout(IInputStateChangeMonitor monitor, long monitorIndex = null, int timerIndex = null) { }

}

