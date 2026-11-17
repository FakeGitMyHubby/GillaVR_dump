namespace UnityEngine.Rendering;

internal struct GPUInstanceDataBufferReadback`1 : IEnumerable<TSource>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__10 : IEnumerable<TSource>, T, IEnumerable<TResult>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GPUInstanceDataBufferLayout <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__10(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private GPUInstanceDataBuffer m_InstanceDataBuffer; //Field offset: 0x0
	[CompilerGenerated]
	private NativeArray<TData> <data>k__BackingField; //Field offset: 0x0

	public NativeArray<TData> data
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public void Dispose() { }

	[CompilerGenerated]
	[IsReadOnly]
	public NativeArray<TData> get_data() { }

	public bool Load(CommandBuffer cmd, GPUInstanceDataBuffer instanceDataBuffer) { }

	public T LoadData(GPUComponentHandle component, GPUInstanceIndex gpuInstanceIndex) { }

	[CompilerGenerated]
	private void set_data(NativeArray<TData> value) { }

}

