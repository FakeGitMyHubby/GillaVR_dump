namespace UnityEngine.UIElements.UIR;

internal abstract class GpuUpdater`1 : IEnumerator<KeyValue<TKey, TValue>>
{
	private bool <disposed>k__BackingField; //Field offset: 0x0

	protected bool disposed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected GpuUpdater`1() { }

	public abstract void AdvanceFrame() { }

	public abstract void CompleteUpdate() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected bool get_disposed() { }

	public abstract void ProcessDataSet(DataSet<T> dataSet) { }

	private void set_disposed(bool value) { }

}

