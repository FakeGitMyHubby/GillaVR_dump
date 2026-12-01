namespace System.ComponentModel;

public class Container : IEquatable<T>, T
{
	private sealed class EmptyCustomTypeDescriptor : CustomTypeDescriptor
	{

		public EmptyCustomTypeDescriptor() { }

	}

	private ISite[] sites; //Field offset: 0x10
	private int siteCount; //Field offset: 0x18
	private ComponentCollection components; //Field offset: 0x20
	private ContainerFilterService filter; //Field offset: 0x28
	private bool checkedFilter; //Field offset: 0x30
	private object syncObj; //Field offset: 0x38

	public virtual ComponentCollection Components
	{
		 get { } //Length: 1016
	}

	public Container() { }

	public virtual void Add(IComponent component) { }

	public virtual void Add(IComponent component, string name) { }

	protected virtual ISite CreateSite(IComponent component, string name) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public virtual ComponentCollection get_Components() { }

	protected virtual object GetService(Type service) { }

	public virtual void Remove(IComponent component) { }

	private void Remove(IComponent component, bool preserveSite) { }

	protected void RemoveWithoutUnsiting(IComponent component) { }

	protected virtual void ValidateName(IComponent component, string name) { }

}

