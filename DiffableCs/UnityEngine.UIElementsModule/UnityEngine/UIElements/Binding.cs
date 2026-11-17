namespace UnityEngine.UIElements;

[UxmlObject]
public abstract class Binding
{
	private bool m_Dirty; //Field offset: 0x10
	private BindingUpdateTrigger m_UpdateTrigger; //Field offset: 0x14

	public bool isDirty
	{
		 get { } //Length: 8
	}

	[CreateProperty]
	public BindingUpdateTrigger updateTrigger
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Binding() { }

	internal void ClearDirty() { }

	public bool get_isDirty() { }

	public BindingUpdateTrigger get_updateTrigger() { }

	public static BindingLogLevel GetGlobalLogLevel() { }

	public static BindingLogLevel GetPanelLogLevel(IPanel panel) { }

	public void MarkDirty() { }

	protected internal virtual void OnActivated(in BindingActivationContext context) { }

	protected internal virtual void OnDataSourceChanged(in DataSourceContextChanged context) { }

	protected internal virtual void OnDeactivated(in BindingActivationContext context) { }

	public static void ResetPanelLogLevel(IPanel panel) { }

	public void set_updateTrigger(BindingUpdateTrigger value) { }

	public static void SetGlobalLogLevel(BindingLogLevel logLevel) { }

	public static void SetPanelLogLevel(IPanel panel, BindingLogLevel logLevel) { }

}

