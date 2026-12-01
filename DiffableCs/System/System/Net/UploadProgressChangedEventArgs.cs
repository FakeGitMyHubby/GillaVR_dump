namespace System.Net;

public class UploadProgressChangedEventArgs : ProgressChangedEventArgs
{
	private readonly long <BytesReceived>k__BackingField; //Field offset: 0x20
	private readonly long <TotalBytesToReceive>k__BackingField; //Field offset: 0x28
	private readonly long <BytesSent>k__BackingField; //Field offset: 0x30
	private readonly long <TotalBytesToSend>k__BackingField; //Field offset: 0x38

	public long BytesReceived
	{
		 get { } //Length: 8
	}

	public long BytesSent
	{
		 get { } //Length: 8
	}

	public long TotalBytesToReceive
	{
		 get { } //Length: 8
	}

	public long TotalBytesToSend
	{
		 get { } //Length: 8
	}

	internal UploadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesSent, long totalBytesToSend, long bytesReceived, long totalBytesToReceive) { }

	internal UploadProgressChangedEventArgs() { }

	public long get_BytesReceived() { }

	public long get_BytesSent() { }

	public long get_TotalBytesToReceive() { }

	public long get_TotalBytesToSend() { }

}

