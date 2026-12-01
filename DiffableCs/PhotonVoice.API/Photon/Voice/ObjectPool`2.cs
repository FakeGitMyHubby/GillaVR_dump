namespace Photon.Voice;

public abstract class ObjectPool`2 : T, ParallelForJobStruct<OpacityIdUpdateJob>
{
	protected int capacity; //Field offset: 0x0
	protected TInfo info; //Field offset: 0x0
	private TType[] freeObj; //Field offset: 0x0
	protected int pos; //Field offset: 0x0
	protected string name; //Field offset: 0x0
	private bool inited; //Field offset: 0x0

	public TInfo Info
	{
		 get { } //Length: 24
	}

	internal string LogPrefix
	{
		 get { } //Length: 108
	}

	public ObjectPool`2(int capacity, string name, TInfo info) { }

	protected abstract TType createObject(TInfo info) { }

	protected abstract void destroyObject(TType obj) { }

	public void Dispose() { }

	public virtual bool Free(TType obj, TInfo objInfo) { }

	public virtual bool Free(TType obj) { }

	public TInfo get_Info() { }

	internal string get_LogPrefix() { }

	protected abstract bool infosMatch(TInfo i0, TInfo i1) { }

	private void init(TInfo info) { }

	public TType New() { }

	public TType New(TInfo info) { }

}

