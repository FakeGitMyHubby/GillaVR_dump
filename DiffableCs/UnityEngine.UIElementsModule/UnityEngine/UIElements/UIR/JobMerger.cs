namespace UnityEngine.UIElements.UIR;

internal class JobMerger : TValue
{
	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	private NativeArray<JobHandle> m_Jobs; //Field offset: 0x10
	private int m_JobCount; //Field offset: 0x20
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x24

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static JobMerger() { }

	public JobMerger(int capacity) { }

	public void Add(JobHandle job) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public JobHandle MergeAndReset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

