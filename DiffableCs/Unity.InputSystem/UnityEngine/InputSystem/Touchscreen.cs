namespace UnityEngine.InputSystem;

[InputControlLayout(stateType = typeof(TouchscreenState), isGenericTypeOfDevice = True)]
public class Touchscreen : Pointer, T, T12, T
{
	private static readonly ProfilerMarker k_TouchscreenUpdateMarker; //Field offset: 0x0
	private static readonly ProfilerMarker k_TouchAllocateMarker; //Field offset: 0x8
	[CompilerGenerated]
	private static Touchscreen <current>k__BackingField; //Field offset: 0x10
	internal static float s_TapTime; //Field offset: 0x18
	internal static float s_TapDelayTime; //Field offset: 0x1C
	internal static float s_TapRadiusSquared; //Field offset: 0x20
	[CompilerGenerated]
	private TouchControl <primaryTouch>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private ReadOnlyArray<TouchControl> <touches>k__BackingField; //Field offset: 0x1C0

	public static Touchscreen current
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		internal set { } //Length: 96
	}

	public TouchControl primaryTouch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	protected TouchControl[] touchControlArray
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public ReadOnlyArray<TouchControl> touches
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		protected set { } //Length: 24
	}

	private static Touchscreen() { }

	public Touchscreen() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public static Touchscreen get_current() { }

	[CompilerGenerated]
	public TouchControl get_primaryTouch() { }

	protected TouchControl[] get_touchControlArray() { }

	[CompilerGenerated]
	public ReadOnlyArray<TouchControl> get_touches() { }

	public override void MakeCurrent() { }

	internal static bool MergeForward(InputEventPtr currentEventPtr, InputEventPtr nextEventPtr) { }

	protected void OnNextUpdate() { }

	protected override void OnRemoved() { }

	protected void OnStateEvent(InputEventPtr eventPtr) { }

	[CompilerGenerated]
	internal static void set_current(Touchscreen value) { }

	[CompilerGenerated]
	protected void set_primaryTouch(TouchControl value) { }

	protected void set_touchControlArray(TouchControl[] value) { }

	[CompilerGenerated]
	protected void set_touches(ReadOnlyArray<TouchControl> value) { }

	private static void TriggerTap(TouchControl control, ref TouchState state, InputEventPtr eventPtr) { }

	private void UnityEngine.InputSystem.LowLevel.ICustomDeviceReset.Reset() { }

	private bool UnityEngine.InputSystem.LowLevel.IEventMerger.MergeForward(InputEventPtr currentEventPtr, InputEventPtr nextEventPtr) { }

	private bool UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.GetStateOffsetForEvent(InputControl control, InputEventPtr eventPtr, ref uint offset) { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnNextUpdate() { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnStateEvent(InputEventPtr eventPtr) { }

}

