namespace UnityEngine.InputSystem;

public class Touchscreen : Pointer, IEquatable<StylePropertyName>, T, IEquatable<StyleTextShadow>
{
	private static readonly ProfilerMarker k_TouchscreenUpdateMarker; //Field offset: 0x0
	private static readonly ProfilerMarker k_TouchAllocateMarker; //Field offset: 0x8
	private static Touchscreen <current>k__BackingField; //Field offset: 0x10
	internal static float s_TapTime; //Field offset: 0x18
	internal static float s_TapDelayTime; //Field offset: 0x1C
	internal static float s_TapRadiusSquared; //Field offset: 0x20
	private TouchControl <primaryTouch>k__BackingField; //Field offset: 0x1B8
	private ReadOnlyArray<TouchControl> <touches>k__BackingField; //Field offset: 0x1C0

	public static Touchscreen current
	{
		 get { } //Length: 88
		internal set { } //Length: 96
	}

	public TouchControl primaryTouch
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	protected TouchControl[] touchControlArray
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public ReadOnlyArray<TouchControl> touches
	{
		 get { } //Length: 12
		protected set { } //Length: 24
	}

	private static Touchscreen() { }

	public Touchscreen() { }

	protected override void FinishSetup() { }

	public static Touchscreen get_current() { }

	public TouchControl get_primaryTouch() { }

	protected TouchControl[] get_touchControlArray() { }

	public ReadOnlyArray<TouchControl> get_touches() { }

	public override void MakeCurrent() { }

	internal static bool MergeForward(InputEventPtr currentEventPtr, InputEventPtr nextEventPtr) { }

	protected void OnNextUpdate() { }

	protected override void OnRemoved() { }

	protected void OnStateEvent(InputEventPtr eventPtr) { }

	internal static void set_current(Touchscreen value) { }

	protected void set_primaryTouch(TouchControl value) { }

	protected void set_touchControlArray(TouchControl[] value) { }

	protected void set_touches(ReadOnlyArray<TouchControl> value) { }

	private static void TriggerTap(TouchControl control, ref TouchState state, InputEventPtr eventPtr) { }

	private void UnityEngine.InputSystem.LowLevel.ICustomDeviceReset.Reset() { }

	private bool UnityEngine.InputSystem.LowLevel.IEventMerger.MergeForward(InputEventPtr currentEventPtr, InputEventPtr nextEventPtr) { }

	private bool UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.GetStateOffsetForEvent(InputControl control, InputEventPtr eventPtr, ref uint offset) { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnNextUpdate() { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnStateEvent(InputEventPtr eventPtr) { }

}

