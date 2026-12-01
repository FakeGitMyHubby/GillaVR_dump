namespace UnityEngine.Rendering;

internal struct GPUInstanceDataBufferReadback`1 : T
{
	private sealed class <GetEnumerator>d__10 : T, List<Limb>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GPUInstanceDataBufferLayout <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__10(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private GPUInstanceDataBuffer m_InstanceDataBuffer; //Field offset: 0x0
	private NativeArray<T> <data>k__BackingField; //Field offset: 0x0

	public NativeArray<T> data
	{
		 get { } //Length: 12
		private set { } //Length: 8
	}

	public void Dispose() { }

	public NativeArray<T> get_data() { }

	public bool Load(CommandBuffer cmd, GPUInstanceDataBuffer instanceDataBuffer) { }

	public T LoadData(GPUComponentHandle component, GPUInstanceIndex gpuInstanceIndex) { }

	private void set_data(NativeArray<T> value) { }

}

