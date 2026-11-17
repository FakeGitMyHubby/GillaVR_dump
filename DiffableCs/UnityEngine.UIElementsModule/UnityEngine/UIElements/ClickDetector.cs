namespace UnityEngine.UIElements;

internal class ClickDetector
{
	[Flags]
	public enum DragDirection : int
	{
		None = null,
		LowToHigh = null,
		HighToLow = null,
		Free = null,
	}

	[CompilerGenerated]
	private static int <s_DoubleClickTime>k__BackingField; //Field offset: 0x0
	private List<ButtonClickStatus> m_ClickStatus; //Field offset: 0x10

	internal static int s_DoubleClickTime
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 92
	}

	private static ClickDetector() { }

	public ClickDetector() { }

	private void CancelClickTracking(EventBase evt) { }

	internal void Cleanup(List<VisualElement> elements) { }

	private static bool ContainsPointer(VisualElement element, IPointerEvent pe) { }

	[CompilerGenerated]
	internal static int get_s_DoubleClickTime() { }

	public void ProcessEvent(PointerEventBase<TEvent> evt) { }

	private void SendClickEvent(EventBase evt) { }

	[CompilerGenerated]
	internal static void set_s_DoubleClickTime(int value) { }

	private void StartClickTracking(EventBase evt) { }

}

