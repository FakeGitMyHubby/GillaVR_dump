namespace UnityEngine.Rendering.Universal;

internal abstract class DecalChunk : KeyValuePair<int, PassCompatibilityInfo>
{
	private int <count>k__BackingField; //Field offset: 0x10
	private int <capacity>k__BackingField; //Field offset: 0x14
	private JobHandle <currentJobHandle>k__BackingField; //Field offset: 0x18

	public int capacity
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int count
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public JobHandle currentJobHandle
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	protected DecalChunk() { }

	public virtual void Dispose() { }

	public int get_capacity() { }

	public int get_count() { }

	public JobHandle get_currentJobHandle() { }

	public virtual void Push() { }

	public abstract void RemoveAtSwapBack(int index) { }

	protected void RemoveAtSwapBack(ref NativeArray<TSettingsInterfaceType> array, int index, int count) { }

	protected void RemoveAtSwapBack(ref TSettingsInterfaceType[] array, int index, int count) { }

	protected void ResizeNativeArray(ref TransformAccessArray array, DecalProjector[] decalProjectors, int capacity) { }

	protected void set_capacity(int value) { }

	protected void set_count(int value) { }

	public void set_currentJobHandle(JobHandle value) { }

	public abstract void SetCapacity(int capacity) { }

}

