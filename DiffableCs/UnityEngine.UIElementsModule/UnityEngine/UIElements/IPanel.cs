namespace UnityEngine.UIElements;

public interface IPanel : IEnumerator<TMiddle>
{

	public ContextType contextType
	{
		 get { } //Length: 0
	}

	public EventDispatcher dispatcher
	{
		 get { } //Length: 0
	}

	public FocusController focusController
	{
		 get { } //Length: 0
	}

	public bool isDirty
	{
		 get { } //Length: 0
	}

	public float scaledPixelsPerPoint
	{
		 get { } //Length: 0
	}

	public VisualElement visualTree
	{
		 get { } //Length: 0
	}

	public ContextType get_contextType() { }

	public EventDispatcher get_dispatcher() { }

	public FocusController get_focusController() { }

	public bool get_isDirty() { }

	public float get_scaledPixelsPerPoint() { }

	public VisualElement get_visualTree() { }

}

