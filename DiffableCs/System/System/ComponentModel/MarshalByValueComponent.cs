namespace System.ComponentModel;

[DesignerCategory("Component")]
[TypeConverter(typeof(ComponentConverter))]
public class MarshalByValueComponent : T, T2, T
{
	private static readonly object s_eventDisposed; //Field offset: 0x0
	private ISite _site; //Field offset: 0x10
	private EventHandlerList _events; //Field offset: 0x18

	public event EventHandler Disposed
	{
		 add { } //Length: 136
		 remove { } //Length: 136
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public virtual IContainer Container
	{
		 get { } //Length: 176
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public virtual bool DesignMode
	{
		 get { } //Length: 176
	}

	protected EventHandlerList Events
	{
		 get { } //Length: 112
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(0)]
	public virtual ISite Site
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static MarshalByValueComponent() { }

	public MarshalByValueComponent() { }

	public void add_Disposed(EventHandler value) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public virtual IContainer get_Container() { }

	public virtual bool get_DesignMode() { }

	protected EventHandlerList get_Events() { }

	public virtual ISite get_Site() { }

	public virtual object GetService(Type service) { }

	public void remove_Disposed(EventHandler value) { }

	public virtual void set_Site(ISite value) { }

	public override string ToString() { }

}

