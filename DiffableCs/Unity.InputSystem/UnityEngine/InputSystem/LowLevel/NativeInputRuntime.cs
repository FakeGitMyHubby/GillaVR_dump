namespace UnityEngine.InputSystem.LowLevel;

internal class NativeInputRuntime : T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<InputUpdateType> value; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <set_onBeforeUpdate>b__0(NativeInputUpdateType updateType) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public Func<InputUpdateType, bool> value; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <set_onShouldRunUpdate>b__0(NativeInputUpdateType updateType) { }

	}

	public struct SerializedState
	{
		public InputUpdateType lastUpdateType; //Field offset: 0x0
		public UpdateStepCount playerUpdateStepCount; //Field offset: 0x4

	}

	public static readonly NativeInputRuntime instance; //Field offset: 0x0
	private bool m_RunInBackground; //Field offset: 0x10
	private Action m_ShutdownMethod; //Field offset: 0x18
	private InputUpdateDelegate m_OnUpdate; //Field offset: 0x20
	private Action<InputUpdateType> m_OnBeforeUpdate; //Field offset: 0x28
	private Func<InputUpdateType, bool> m_OnShouldRunUpdate; //Field offset: 0x30
	private bool m_DidCallOnShutdown; //Field offset: 0x38
	private Action<bool> m_FocusChangedMethod; //Field offset: 0x40

	public double currentTime
	{
		 get { } //Length: 80
	}

	public double currentTimeForFixedUpdate
	{
		 get { } //Length: 40
	}

	public double currentTimeOffsetToRealtimeSinceStartup
	{
		 get { } //Length: 80
	}

	public bool isPlayerFocused
	{
		 get { } //Length: 80
	}

	public bool normalizeScrollWheelDelta
	{
		 get { } //Length: 80
		 set { } //Length: 88
	}

	public Action<InputUpdateType> onBeforeUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 304
	}

	public Action<int, string> onDeviceDiscovered
	{
		 get { } //Length: 136
		 set { } //Length: 88
	}

	public Action<bool> onPlayerFocusChanged
	{
		 get { } //Length: 8
		 set { } //Length: 272
	}

	public Func<InputUpdateType, bool> onShouldRunUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 304
	}

	public Action onShutdown
	{
		 get { } //Length: 8
		 set { } //Length: 272
	}

	public InputUpdateDelegate onUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 288
	}

	public float pollingFrequency
	{
		 get { } //Length: 80
		 set { } //Length: 96
	}

	public bool runInBackground
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	public ScreenOrientation screenOrientation
	{
		 get { } //Length: 8
	}

	public Vector2 screenSize
	{
		 get { } //Length: 48
	}

	public float scrollWheelDeltaPerTick
	{
		 get { } //Length: 80
	}

	public float unscaledGameTime
	{
		 get { } //Length: 8
	}

	private static NativeInputRuntime() { }

	public NativeInputRuntime() { }

	public int AllocateDeviceId() { }

	public long DeviceCommand(int deviceId, InputDeviceCommand* commandPtr) { }

	public double get_currentTime() { }

	public double get_currentTimeForFixedUpdate() { }

	public double get_currentTimeOffsetToRealtimeSinceStartup() { }

	public bool get_isPlayerFocused() { }

	public bool get_normalizeScrollWheelDelta() { }

	public Action<InputUpdateType> get_onBeforeUpdate() { }

	public Action<int, string> get_onDeviceDiscovered() { }

	public Action<bool> get_onPlayerFocusChanged() { }

	public Func<InputUpdateType, bool> get_onShouldRunUpdate() { }

	public Action get_onShutdown() { }

	public InputUpdateDelegate get_onUpdate() { }

	public float get_pollingFrequency() { }

	public bool get_runInBackground() { }

	public ScreenOrientation get_screenOrientation() { }

	public Vector2 get_screenSize() { }

	public float get_scrollWheelDeltaPerTick() { }

	public float get_unscaledGameTime() { }

	private void OnFocusChanged(bool focus) { }

	private void OnShutdown() { }

	private bool OnWantsToShutdown() { }

	public void QueueEvent(InputEvent* ptr) { }

	public void set_normalizeScrollWheelDelta(bool value) { }

	public void set_onBeforeUpdate(Action<InputUpdateType> value) { }

	public void set_onDeviceDiscovered(Action<int, string> value) { }

	public void set_onPlayerFocusChanged(Action<bool> value) { }

	public void set_onShouldRunUpdate(Func<InputUpdateType, bool> value) { }

	public void set_onShutdown(Action value) { }

	public void set_onUpdate(InputUpdateDelegate value) { }

	public void set_pollingFrequency(float value) { }

	public void set_runInBackground(bool value) { }

	public void Update(InputUpdateType updateType) { }

}

