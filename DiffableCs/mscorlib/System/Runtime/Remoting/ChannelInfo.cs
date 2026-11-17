namespace System.Runtime.Remoting;

internal class ChannelInfo : T
{
	private object[] channelData; //Field offset: 0x10

	public object[] ChannelData
	{
		 get { } //Length: 8
	}

	public ChannelInfo() { }

	public ChannelInfo(object remoteChannelData) { }

	public object[] get_ChannelData() { }

}

