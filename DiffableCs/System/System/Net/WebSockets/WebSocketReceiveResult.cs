namespace System.Net.WebSockets;

public class WebSocketReceiveResult
{
	private readonly int <Count>k__BackingField; //Field offset: 0x10
	private readonly bool <EndOfMessage>k__BackingField; //Field offset: 0x14
	private readonly WebSocketMessageType <MessageType>k__BackingField; //Field offset: 0x18
	private readonly Nullable<WebSocketCloseStatus> <CloseStatus>k__BackingField; //Field offset: 0x1C
	private readonly string <CloseStatusDescription>k__BackingField; //Field offset: 0x28

	public int Count
	{
		 get { } //Length: 8
	}

	public bool EndOfMessage
	{
		 get { } //Length: 8
	}

	public WebSocketMessageType MessageType
	{
		 get { } //Length: 8
	}

	public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage) { }

	public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage, Nullable<WebSocketCloseStatus> closeStatus, string closeStatusDescription) { }

	public int get_Count() { }

	public bool get_EndOfMessage() { }

	public WebSocketMessageType get_MessageType() { }

}

