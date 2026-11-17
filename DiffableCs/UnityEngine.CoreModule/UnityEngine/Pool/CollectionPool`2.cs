namespace UnityEngine.Pool;

public class CollectionPool`2
{
	[RequiredByNativeCode]
	public struct ObjectDispatcherPostLateUpdate
	{

	}

	internal static readonly ObjectPool<TCollection> s_Pool; //Field offset: 0x0

	private static CollectionPool`2() { }

	public static TCollection Get() { }

	public static PooledObject<TCollection> Get(out TCollection value) { }

	public static void Release(TCollection toRelease) { }

}

