namespace Fusion.Sockets;

public struct NetNotifyDataInfo
{
	private readonly StateType* _state; //Field offset: 0x0

	public int FragmentCount
	{
		 get { } //Length: 24
	}

	public nuint UserData
	{
		 get { } //Length: 24
	}

	internal NetNotifyDataInfo(StateType* state) { }

	public int get_FragmentCount() { }

	public nuint get_UserData() { }

}

