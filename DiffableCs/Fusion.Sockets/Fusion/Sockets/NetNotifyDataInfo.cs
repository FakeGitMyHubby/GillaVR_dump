namespace Fusion.Sockets;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct NetNotifyDataInfo
{
	private readonly StateType* _state; //Field offset: 0x0

	public int FragmentCount
	{
		 get { } //Length: 24
	}

	[NativeInteger]
	public nuint UserData
	{
		 get { } //Length: 24
	}

	internal NetNotifyDataInfo(StateType* state) { }

	public int get_FragmentCount() { }

	public nuint get_UserData() { }

}

