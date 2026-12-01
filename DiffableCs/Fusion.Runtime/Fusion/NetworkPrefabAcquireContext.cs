namespace Fusion;

public struct NetworkPrefabAcquireContext
{
	public readonly NetworkPrefabId PrefabId; //Field offset: 0x0
	public readonly NetworkObjectMeta Meta; //Field offset: 0x8
	public readonly bool IsSynchronous; //Field offset: 0x10
	public readonly bool DontDestroyOnLoad; //Field offset: 0x11

	public Span<int> Data
	{
		 get { } //Length: 208
	}

	public bool HasHeader
	{
		 get { } //Length: 16
	}

	public NetworkPrefabAcquireContext(in NetworkObjectAcquireContext context) { }

	public Span<int> get_Data() { }

	public bool get_HasHeader() { }

}

