namespace UnityEngine.UIElements.UIR;

internal abstract class GpuUpdater`1 : T2
{
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected GpuUpdater`1() { }

	public abstract void AdvanceFrame() { }

	public abstract void CompleteUpdate() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public abstract void ProcessDataSet(DataSet<T> dataSet) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

