namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
public interface IChannelReceiver : T1
{

	public object ChannelData
	{
		 get { } //Length: 0
	}

	public object get_ChannelData() { }

	public void StartListening(object data) { }

}

