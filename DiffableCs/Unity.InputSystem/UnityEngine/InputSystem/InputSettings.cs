namespace UnityEngine.InputSystem;

public class InputSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <ListControlLayouts>d__100 : TResult, T, T12, T, T12
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string basedOn; //Field offset: 0x28
		public string <>3__basedOn; //Field offset: 0x30
		public InputManager <>4__this; //Field offset: 0x38
		private InternedString <internedBasedOn>5__2; //Field offset: 0x40
		private Enumerator<InternedString, Type> <>7__wrap2; //Field offset: 0x50
		private Enumerator<InternedString, string> <>7__wrap3; //Field offset: 0x80
		private Enumerator<InternedString, Func<InputControlLayout>> <>7__wrap4; //Field offset: 0xB0

		private string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <ListControlLayouts>d__100(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private void <>m__Finally5() { }

		private void <>m__Finally6() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum BackgroundBehavior : int
	{
		ResetAndDisableNonBackgroundDevices = null,
		ResetAndDisableAllDevices = null,
		IgnoreFocus = null,
	}

	public enum EditorInputBehaviorInPlayMode : int
	{
		PointersAndKeyboardsRespectGameViewFocus = null,
		AllDevicesRespectGameViewFocus = null,
		AllDeviceInputAlwaysGoesToGameView = null,
	}

	public enum ScrollDeltaBehavior : int
	{
		UniformAcrossAllPlatforms = null,
		KeepPlatformSpecificInputRange = null,
	}

	public enum UpdateMode : int
	{
		ProcessEventsInDynamicUpdate = null,
		ProcessEventsInFixedUpdate = null,
		ProcessEventsManually = null,
	}

	internal const int s_OldUnsupportedFixedAndDynamicUpdateSetting = null; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Determine which type of devices are used by the application. By default, this is empty meaning that all devices recognized by Unity will be used. Restricting the set of supported devices will make only those devices appear in the input system.")]
	private string[] m_SupportedDevices; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Determine when Unity processes events. By default, accumulated input events are flushed out before each fixed update and before each dynamic update. This setting can be used to restrict event processing to only where the application needs it.")]
	private UpdateMode m_UpdateMode; //Field offset: 0x20
	[SerializeField]
	private ScrollDeltaBehavior m_ScrollDeltaBehavior; //Field offset: 0x24
	[SerializeField]
	private int m_MaxEventBytesPerUpdate; //Field offset: 0x28
	[SerializeField]
	private int m_MaxQueuedEventsPerUpdate; //Field offset: 0x2C
	[SerializeField]
	private bool m_CompensateForScreenOrientation; //Field offset: 0x30
	[SerializeField]
	private BackgroundBehavior m_BackgroundBehavior; //Field offset: 0x34
	[SerializeField]
	private EditorInputBehaviorInPlayMode m_EditorInputBehaviorInPlayMode; //Field offset: 0x38
	[SerializeField]
	private InputActionPropertyDrawerMode m_InputActionPropertyDrawerMode; //Field offset: 0x3C
	[SerializeField]
	private float m_DefaultDeadzoneMin; //Field offset: 0x40
	[SerializeField]
	private float m_DefaultDeadzoneMax; //Field offset: 0x44
	[Min(0.0001)]
	[SerializeField]
	private float m_DefaultButtonPressPoint; //Field offset: 0x48
	[SerializeField]
	private float m_ButtonReleaseThreshold; //Field offset: 0x4C
	[SerializeField]
	private float m_DefaultTapTime; //Field offset: 0x50
	[SerializeField]
	private float m_DefaultSlowTapTime; //Field offset: 0x54
	[SerializeField]
	private float m_DefaultHoldTime; //Field offset: 0x58
	[SerializeField]
	private float m_TapRadius; //Field offset: 0x5C
	[SerializeField]
	private float m_MultiTapDelayTime; //Field offset: 0x60
	[SerializeField]
	private bool m_DisableRedundantEventsMerging; //Field offset: 0x64
	[SerializeField]
	private bool m_ShortcutKeysConsumeInputs; //Field offset: 0x65
	internal HashSet<string> m_FeatureFlags; //Field offset: 0x68

	public BackgroundBehavior backgroundBehavior
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float buttonReleaseThreshold
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool compensateForScreenOrientation
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public float defaultButtonPressPoint
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public float defaultDeadzoneMax
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float defaultDeadzoneMin
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float defaultHoldTime
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float defaultSlowTapTime
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float defaultTapTime
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool disableRedundantEventsMerging
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public EditorInputBehaviorInPlayMode editorInputBehaviorInPlayMode
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	[Obsolete("filterNoiseOnCurrent is deprecated, filtering of noise is always enabled now.", False)]
	public bool filterNoiseOnCurrent
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public InputActionPropertyDrawerMode inputActionPropertyDrawerMode
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public int maxEventBytesPerUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public int maxQueuedEventsPerUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public float multiTapDelayTime
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public ScrollDeltaBehavior scrollDeltaBehavior
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool shortcutKeysConsumeInput
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public ReadOnlyArray<string> supportedDevices
	{
		 get { } //Length: 96
		 set { } //Length: 296
	}

	public float tapRadius
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public UpdateMode updateMode
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public InputSettings() { }

	internal static bool AreEqual(InputSettings a, InputSettings b) { }

	private static bool CompareFeatureFlag(InputSettings a, InputSettings b, string featureName) { }

	private static bool CompareFloats(float a, float b) { }

	private static bool CompareSets(ReadOnlyArray<T> a, ReadOnlyArray<T> b) { }

	public BackgroundBehavior get_backgroundBehavior() { }

	public float get_buttonReleaseThreshold() { }

	public bool get_compensateForScreenOrientation() { }

	public float get_defaultButtonPressPoint() { }

	public float get_defaultDeadzoneMax() { }

	public float get_defaultDeadzoneMin() { }

	public float get_defaultHoldTime() { }

	public float get_defaultSlowTapTime() { }

	public float get_defaultTapTime() { }

	public bool get_disableRedundantEventsMerging() { }

	public EditorInputBehaviorInPlayMode get_editorInputBehaviorInPlayMode() { }

	public bool get_filterNoiseOnCurrent() { }

	public InputActionPropertyDrawerMode get_inputActionPropertyDrawerMode() { }

	public int get_maxEventBytesPerUpdate() { }

	public int get_maxQueuedEventsPerUpdate() { }

	public float get_multiTapDelayTime() { }

	public ScrollDeltaBehavior get_scrollDeltaBehavior() { }

	public bool get_shortcutKeysConsumeInput() { }

	public ReadOnlyArray<string> get_supportedDevices() { }

	public float get_tapRadius() { }

	public UpdateMode get_updateMode() { }

	internal bool IsFeatureEnabled(string featureName) { }

	internal void OnChange() { }

	public void set_backgroundBehavior(BackgroundBehavior value) { }

	public void set_buttonReleaseThreshold(float value) { }

	public void set_compensateForScreenOrientation(bool value) { }

	public void set_defaultButtonPressPoint(float value) { }

	public void set_defaultDeadzoneMax(float value) { }

	public void set_defaultDeadzoneMin(float value) { }

	public void set_defaultHoldTime(float value) { }

	public void set_defaultSlowTapTime(float value) { }

	public void set_defaultTapTime(float value) { }

	public void set_disableRedundantEventsMerging(bool value) { }

	public void set_editorInputBehaviorInPlayMode(EditorInputBehaviorInPlayMode value) { }

	public void set_filterNoiseOnCurrent(bool value) { }

	public void set_inputActionPropertyDrawerMode(InputActionPropertyDrawerMode value) { }

	public void set_maxEventBytesPerUpdate(int value) { }

	public void set_maxQueuedEventsPerUpdate(int value) { }

	public void set_multiTapDelayTime(float value) { }

	public void set_scrollDeltaBehavior(ScrollDeltaBehavior value) { }

	public void set_shortcutKeysConsumeInput(bool value) { }

	public void set_supportedDevices(ReadOnlyArray<string> value) { }

	public void set_tapRadius(float value) { }

	public void set_updateMode(UpdateMode value) { }

	public void SetInternalFeatureFlag(string featureName, bool enabled) { }

}

