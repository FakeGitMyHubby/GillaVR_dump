namespace UnityEngine.UIElements;

public class KeyboardNavigationManipulator : Manipulator
{
	private struct GUIGlobals
	{
		public Matrix4x4 matrix; //Field offset: 0x0
		public Color color; //Field offset: 0x40
		public Color contentColor; //Field offset: 0x50
		public Color backgroundColor; //Field offset: 0x60
		public bool enabled; //Field offset: 0x70
		public bool changed; //Field offset: 0x71
		public int displayIndex; //Field offset: 0x74
		public float pixelsPerPoint; //Field offset: 0x78

	}

	private readonly Action<KeyboardNavigationOperation, EventBase> m_Action; //Field offset: 0x18

	public KeyboardNavigationManipulator(Action<KeyboardNavigationOperation, EventBase> action) { }

	[CompilerGenerated]
	internal static KeyboardNavigationOperation <OnKeyDown>g__GetOperation|4_0(ref <>c__DisplayClass4_0 unnamed_param_0) { }

	private void Invoke(KeyboardNavigationOperation operation, EventBase evt) { }

	internal void OnKeyDown(KeyDownEvent evt) { }

	private void OnNavigationCancel(NavigationCancelEvent evt) { }

	private void OnNavigationMove(NavigationMoveEvent evt) { }

	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	protected override void RegisterCallbacksOnTarget() { }

	protected override void UnregisterCallbacksFromTarget() { }

}

