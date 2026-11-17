namespace UnityEngine.Rendering.RenderGraphModule;

public sealed class RenderGraphObjectPool
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T> <>9__1_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <AllocatePool>b__1_0() { }

	}

	private class SharedObjectPoolBase
	{

		public SharedObjectPoolBase() { }

		public virtual void Clear() { }

	}

	private static DynamicArray<SharedObjectPoolBase> s_AllocatedPools; //Field offset: 0x0
	private Dictionary<ValueTuple<Type, int>, Stack<object>> m_ArrayPool; //Field offset: 0x10
	private List<ValueTuple<object, ValueTuple<Type, int>>> m_AllocatedArrays; //Field offset: 0x18
	private List<MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks; //Field offset: 0x20

	private static RenderGraphObjectPool() { }

	internal RenderGraphObjectPool() { }

	internal void Cleanup() { }

	internal T Get() { }

	public T[] GetTempArray(int size) { }

	public MaterialPropertyBlock GetTempMaterialPropertyBlock() { }

	internal bool IsEmpty() { }

	internal void Release(T value) { }

	internal void ReleaseAllTempAlloc() { }

}

