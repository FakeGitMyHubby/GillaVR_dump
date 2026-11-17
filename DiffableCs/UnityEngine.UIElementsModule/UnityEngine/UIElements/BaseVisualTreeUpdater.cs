namespace UnityEngine.UIElements;

internal abstract class BaseVisualTreeUpdater : TValue, T
{
	private long frameCount; //Field offset: 0x10
	[CompilerGenerated]
	private Action<BaseVisualElementPanel> panelChanged; //Field offset: 0x18
	private BaseVisualElementPanel m_Panel; //Field offset: 0x20

	public event Action<BaseVisualElementPanel> panelChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public BaseVisualElementPanel panel
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public abstract ProfilerMarker profilerMarker
	{
		 get { } //Length: 0
	}

	private long UnityEngine.UIElements.IVisualTreeUpdater.FrameCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VisualElement visualTree
	{
		 get { } //Length: 32
	}

	protected BaseVisualTreeUpdater() { }

	[CompilerGenerated]
	public void add_panelChanged(Action<BaseVisualElementPanel> value) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public BaseVisualElementPanel get_panel() { }

	public abstract ProfilerMarker get_profilerMarker() { }

	public VisualElement get_visualTree() { }

	public abstract void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[CompilerGenerated]
	public void remove_panelChanged(Action<BaseVisualElementPanel> value) { }

	public void set_panel(BaseVisualElementPanel value) { }

	private long UnityEngine.UIElements.IVisualTreeUpdater.get_FrameCount() { }

	private void UnityEngine.UIElements.IVisualTreeUpdater.set_FrameCount(long value) { }

	public abstract void Update() { }

}

