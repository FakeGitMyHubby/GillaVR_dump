namespace UnityEngine.UIElements;

internal class TouchScreenTextEditorEventHandler : TextEditorEventHandler
{
	private static long <Frame>k__BackingField; //Field offset: 0x0
	private static TouchScreenKeyboard <activeTouchScreenKeyboard>k__BackingField; //Field offset: 0x8
	private IVisualElementScheduledItem m_TouchKeyboardPoller; //Field offset: 0x20
	private bool m_IsClicking; //Field offset: 0x28

	private static TouchScreenKeyboard activeTouchScreenKeyboard
	{
		 set { } //Length: 80
	}

	internal static long Frame
	{
		 get { } //Length: 72
		private set { } //Length: 76
	}

	public TouchScreenTextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities) { }

	private void CloseTouchScreenKeyboard() { }

	private void DoPollTouchScreenKeyboard() { }

	internal static long get_Frame() { }

	public override void HandleEventBubbleUp(EventBase evt) { }

	private void OnFocusInEvent() { }

	private void OnFocusOutEvent(FocusOutEvent evt) { }

	private void OnPointerDownEvent() { }

	private void OnPointerUpEvent(PointerUpEvent evt) { }

	private void OpenTouchScreenKeyboard() { }

	private void PollTouchScreenKeyboard() { }

	private static void set_activeTouchScreenKeyboard(TouchScreenKeyboard value) { }

	private static void set_Frame(long value) { }

	private void UpdateStringPositionFromKeyboard() { }

}

