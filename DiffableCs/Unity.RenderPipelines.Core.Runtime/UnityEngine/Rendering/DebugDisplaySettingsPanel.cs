namespace UnityEngine.Rendering;

public abstract class DebugDisplaySettingsPanel : IEquatable<K>, T, IEquatable<K>
{
	private readonly List<Widget> m_Widgets; //Field offset: 0x10
	private readonly DisplayInfoAttribute m_DisplayInfo; //Field offset: 0x18

	public virtual Flags Flags
	{
		 get { } //Length: 8
	}

	public virtual int Order
	{
		 get { } //Length: 24
	}

	public virtual string PanelName
	{
		 get { } //Length: 44
	}

	public Widget[] Widgets
	{
		 get { } //Length: 80
	}

	protected DebugDisplaySettingsPanel() { }

	protected void AddWidget(Widget widget) { }

	protected void Clear() { }

	public virtual void Dispose() { }

	public virtual Flags get_Flags() { }

	public virtual int get_Order() { }

	public virtual string get_PanelName() { }

	public Widget[] get_Widgets() { }

}

