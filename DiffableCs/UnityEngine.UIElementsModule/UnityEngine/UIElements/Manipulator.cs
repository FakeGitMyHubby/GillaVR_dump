namespace UnityEngine.UIElements;

public abstract class Manipulator : T2
{
	private VisualElement m_Target; //Field offset: 0x10

	public VisualElement target
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	protected Manipulator() { }

	public VisualElement get_target() { }

	protected abstract void RegisterCallbacksOnTarget() { }

	public void set_target(VisualElement value) { }

	protected abstract void UnregisterCallbacksFromTarget() { }

}

