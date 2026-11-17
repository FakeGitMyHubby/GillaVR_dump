namespace UnityEngine.InputSystem.Controls;

public class ButtonControl : AxisControl
{
	internal static float s_GlobalDefaultButtonPressPoint; //Field offset: 0x0
	internal const float kMinButtonPressPoint = null; //Field offset: 0x0
	internal static float s_GlobalDefaultButtonReleaseThreshold; //Field offset: 0x4
	private bool m_NeedsToCheckFramePress; //Field offset: 0x12C
	private uint m_UpdateCountLastPressed; //Field offset: 0x130
	private uint m_UpdateCountLastReleased; //Field offset: 0x134
	private bool m_LastUpdateWasPress; //Field offset: 0x138
	[CompilerGenerated]
	private bool <needsToCheckFramePress>k__BackingField; //Field offset: 0x139
	public float pressPoint; //Field offset: 0x13C

	public bool isPressed
	{
		 get { } //Length: 184
	}

	internal bool needsToCheckFramePress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float pressPointOrDefault
	{
		 get { } //Length: 88
	}

	public bool wasPressedThisFrame
	{
		 get { } //Length: 368
	}

	public bool wasReleasedThisFrame
	{
		 get { } //Length: 368
	}

	public ButtonControl() { }

	private void BeginTestingForFramePresses(bool currentlyPressed, bool pressedLastFrame) { }

	public bool get_isPressed() { }

	[CompilerGenerated]
	internal bool get_needsToCheckFramePress() { }

	public float get_pressPointOrDefault() { }

	public bool get_wasPressedThisFrame() { }

	public bool get_wasReleasedThisFrame() { }

	public bool IsValueConsideredPressed(float value) { }

	[CompilerGenerated]
	private void set_needsToCheckFramePress(bool value) { }

	internal void UpdateWasPressed() { }

}

