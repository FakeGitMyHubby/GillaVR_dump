namespace Photon.Voice;

public abstract class DeviceEnumeratorBase : IEnumerator<KVPair<TKey, TValue>>, T, IEnumerator<KVPair<TKey, TValue>>, T
{
	protected List<DeviceInfo> devices; //Field offset: 0x10
	protected ILogger logger; //Field offset: 0x18
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x20
	private Action onReady; //Field offset: 0x28

	public virtual string Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public virtual bool IsSupported
	{
		 get { } //Length: 8
	}

	public Action OnReady
	{
		protected get { } //Length: 8
		 set { } //Length: 64
	}

	public DeviceEnumeratorBase(ILogger logger) { }

	public abstract void Dispose() { }

	[CompilerGenerated]
	public virtual string get_Error() { }

	public virtual bool get_IsSupported() { }

	protected Action get_OnReady() { }

	public IEnumerator<DeviceInfo> GetEnumerator() { }

	public abstract void Refresh() { }

	[CompilerGenerated]
	protected virtual void set_Error(string value) { }

	public void set_OnReady(Action value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

