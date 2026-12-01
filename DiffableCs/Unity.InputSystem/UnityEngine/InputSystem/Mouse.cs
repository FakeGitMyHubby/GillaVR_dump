namespace UnityEngine.InputSystem;

public class Mouse : Pointer, IEquatable<StyleBackground>
{
	private static Mouse <current>k__BackingField; //Field offset: 0x0
	internal static Mouse s_PlatformMouseDevice; //Field offset: 0x8
	private DeltaControl <scroll>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <leftButton>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <middleButton>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <rightButton>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <backButton>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <forwardButton>k__BackingField; //Field offset: 0x1E0
	private IntegerControl <clickCount>k__BackingField; //Field offset: 0x1E8

	public ButtonControl backButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public IntegerControl clickCount
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static Mouse current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public ButtonControl forwardButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl leftButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl middleButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl rightButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public DeltaControl scroll
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Mouse() { }

	protected override void FinishSetup() { }

	public ButtonControl get_backButton() { }

	public IntegerControl get_clickCount() { }

	public static Mouse get_current() { }

	public ButtonControl get_forwardButton() { }

	public ButtonControl get_leftButton() { }

	public ButtonControl get_middleButton() { }

	public ButtonControl get_rightButton() { }

	public DeltaControl get_scroll() { }

	public override void MakeCurrent() { }

	protected override void OnAdded() { }

	protected void OnNextUpdate() { }

	protected override void OnRemoved() { }

	protected void OnStateEvent(InputEventPtr eventPtr) { }

	protected void set_backButton(ButtonControl value) { }

	protected void set_clickCount(IntegerControl value) { }

	private static void set_current(Mouse value) { }

	protected void set_forwardButton(ButtonControl value) { }

	protected void set_leftButton(ButtonControl value) { }

	protected void set_middleButton(ButtonControl value) { }

	protected void set_rightButton(ButtonControl value) { }

	protected void set_scroll(DeltaControl value) { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnNextUpdate() { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnStateEvent(InputEventPtr eventPtr) { }

	public void WarpCursorPosition(Vector2 position) { }

}

