namespace System.Runtime.Remoting.Channels;

public interface IChannelSender : T
{

	public IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI) { }

}

