namespace System.ComponentModel;

public class Component : MarshalByRefObject, IEquatable<T>, T
{
	private static readonly object EventDisposed; //Field offset: 0x0
	private ISite site; //Field offset: 0x18
	private EventHandlerList events; //Field offset: 0x20

	public event EventHandler Disposed
	{
		 add { } //Length: 140
		 remove { } //Length: 140
	}

	protected virtual bool CanRaiseEvents
	{
		 get { } //Length: 8
	}

	internal bool CanRaiseEventsInternal
	{
		 get { } //Length: 12
	}

	public IContainer Container
	{
		 get { } //Length: 176
	}

	protected bool DesignMode
	{
		 get { } //Length: 176
	}

	protected EventHandlerList Events
	{
		 get { } //Length: 120
	}

	public virtual ISite Site
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Component() { }

	public Component() { }

	public void add_Disposed(EventHandler value) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	protected virtual bool get_CanRaiseEvents() { }

	internal bool get_CanRaiseEventsInternal() { }

	public IContainer get_Container() { }

	protected bool get_DesignMode() { }

	protected EventHandlerList get_Events() { }

	public virtual ISite get_Site() { }

	protected virtual object GetService(Type service) { }

	public void remove_Disposed(EventHandler value) { }

	public virtual void set_Site(ISite value) { }

	public override string ToString() { }

}

