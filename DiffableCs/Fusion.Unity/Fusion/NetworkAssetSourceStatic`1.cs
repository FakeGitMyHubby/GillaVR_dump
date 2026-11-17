namespace Fusion;

public class NetworkAssetSourceStatic`1
{
	[FormerlySerializedAs("Prefab")]
	public T Object; //Field offset: 0x0

	public string Description
	{
		 get { } //Length: 200
	}

	public bool IsCompleted
	{
		 get { } //Length: 8
	}

	[Obsolete("Use Object instead")]
	public T Prefab
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NetworkAssetSourceStatic`1() { }

	public void Acquire(bool synchronous) { }

	public string get_Description() { }

	public bool get_IsCompleted() { }

	public T get_Prefab() { }

	public void Release() { }

	public void set_Prefab(T value) { }

	public T WaitForResult() { }

}

