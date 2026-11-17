namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/BurstLike/BurstLike.bindings.h")]
[StaticAccessor("BurstLike", 2)]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule", "UnityEngine.AudioModule"})]
internal static class BurstLike
{
	[ExcludeFromDocs]
	public struct Enumerator : T, Action<ScriptableRenderContext, List<Camera>>, T
	{
		private NativeSlice<T> m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 100
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 132
		}

		public Enumerator(ref NativeSlice<T> array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[IsReadOnly]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule", "UnityEngine.AudioModule"})]
	internal struct SharedStatic`1
	{
		private readonly void* _buffer; //Field offset: 0x0

		public T Data
		{
			 get { } //Length: 44
		}

		private SharedStatic`1(void* buffer) { }

		public T get_Data() { }

		public static SharedStatic<T> GetOrCreate(uint alignment = null) { }

	}


}

