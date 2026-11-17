namespace UnityEngine.UIElements.UIR;

internal class OpacityIdAccelerator : T
{
	public struct Enumerator
	{
		private NativePagedList<T> m_NativePagedList; //Field offset: 0x0
		private NativeArray<T> m_CurrentPage; //Field offset: 0x0
		private int m_IndexInCurrentPage; //Field offset: 0x0
		private int m_IndexOfCurrentPage; //Field offset: 0x0
		private int m_CountInCurrentPage; //Field offset: 0x0

		public Enumerator(NativePagedList<T> nativePagedList, int offset) { }

		public T GetNext() { }

		public bool HasNext() { }

	}

	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	private NativeArray<JobHandle> m_Jobs; //Field offset: 0x10
	private int m_NextJobIndex; //Field offset: 0x20
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x24

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static OpacityIdAccelerator() { }

	public OpacityIdAccelerator() { }

	public void CompleteJobs() { }

	public void CreateJob(NativeSlice<Vertex> oldVerts, NativeSlice<Vertex> newVerts, Color32 opacityData, int vertexCount) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

