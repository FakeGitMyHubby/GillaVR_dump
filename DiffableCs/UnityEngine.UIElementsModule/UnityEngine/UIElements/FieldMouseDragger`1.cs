namespace UnityEngine.UIElements;

public class FieldMouseDragger`1 : BaseFieldMouseDragger
{
	private readonly IValueField<T> m_DrivenField; //Field offset: 0x0
	private VisualElement m_DragElement; //Field offset: 0x0
	private Rect m_DragHotZone; //Field offset: 0x0
	private bool <dragging>k__BackingField; //Field offset: 0x0
	private T <startValue>k__BackingField; //Field offset: 0x0

	public bool dragging
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public T startValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FieldMouseDragger`1(IValueField<T> drivenField) { }

	private bool CanStartDrag(int button, Vector2 localPosition) { }

	public bool get_dragging() { }

	public T get_startValue() { }

	private void ProcessDownEvent(EventBase evt) { }

	private void ProcessMoveEvent(bool shiftKey, bool altKey, Vector2 deltaPosition) { }

	private void ProcessUpEvent(EventBase evt, int pointerId) { }

	public void set_dragging(bool value) { }

	public void set_startValue(T value) { }

	public sealed override void SetDragZone(VisualElement dragElement, Rect hotZone) { }

	private void UpdateValueOnKeyDown(KeyDownEvent evt) { }

	private void UpdateValueOnPointerDown(PointerDownEvent evt) { }

	private void UpdateValueOnPointerMove(PointerMoveEvent evt) { }

	private void UpdateValueOnPointerUp(PointerUpEvent evt) { }

}

