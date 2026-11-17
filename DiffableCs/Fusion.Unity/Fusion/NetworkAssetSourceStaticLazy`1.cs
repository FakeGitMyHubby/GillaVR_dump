namespace Fusion;

public class NetworkAssetSourceStaticLazy`1
{
	[FormerlySerializedAs("Prefab")]
	public LazyLoadReference<T> Object; //Field offset: 0x0

	public string Description
	{
		 get { } //Length: 236
	}

	public bool IsCompleted
	{
		 get { } //Length: 8
	}

	[Obsolete("Use Object instead")]
	public LazyLoadReference<T> Prefab
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetworkAssetSourceStaticLazy`1() { }

	public void Acquire(bool synchronous) { }

	public string get_Description() { }

	public bool get_IsCompleted() { }

	public LazyLoadReference<T> get_Prefab() { }

	public void Release() { }

	public void set_Prefab(LazyLoadReference<T> value) { }

	public T WaitForResult() { }

}

