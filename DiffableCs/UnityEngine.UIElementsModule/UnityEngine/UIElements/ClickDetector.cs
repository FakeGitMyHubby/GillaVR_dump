namespace UnityEngine.UIElements;

internal class ClickDetector
{
	public enum DragDirection : int
	{
		None = null,
		LowToHigh = null,
		HighToLow = null,
		Free = null,
	}

	private static int <s_DoubleClickTime>k__BackingField; //Field offset: 0x0
	private List<ButtonClickStatus> m_ClickStatus; //Field offset: 0x10

	internal static int s_DoubleClickTime
	{
		 get { } //Length: 88
		 set { } //Length: 92
	}

	private static ClickDetector() { }

	public ClickDetector() { }

	private void CancelClickTracking(EventBase evt) { }

	internal void Cleanup(List<VisualElement> elements) { }

	private static bool ContainsPointer(VisualElement element, IPointerEvent pe) { }

	internal static int get_s_DoubleClickTime() { }

	public void ProcessEvent(PointerEventBase<T> evt) { }

	private void SendClickEvent(EventBase evt) { }

	internal static void set_s_DoubleClickTime(int value) { }

	private void StartClickTracking(EventBase evt) { }

}

