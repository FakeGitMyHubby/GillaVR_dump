namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
public interface IChannelSender : T
{

	public IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI) { }

}

