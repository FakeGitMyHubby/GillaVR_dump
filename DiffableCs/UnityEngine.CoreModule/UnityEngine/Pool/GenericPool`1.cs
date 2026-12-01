namespace UnityEngine.Pool;

public class GenericPool`1
{
	private sealed class <>c
	{
		public static readonly <>c<TManagedElementType, TMarsahlledElementType> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TManagedElementType <.cctor>b__5_0() { }

		internal void <.cctor>b__5_1(TManagedElementType l) { }

	}

	internal static readonly ObjectPool<TItem> s_Pool; //Field offset: 0x0

	private static GenericPool`1() { }

	public static TItem Get() { }

	public static PooledObject<TItem> Get(out TItem value) { }

	public static void Release(TItem toRelease) { }

}

