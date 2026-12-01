namespace System.Net;

public class DownloadProgressChangedEventArgs : ProgressChangedEventArgs
{
	private readonly long <BytesReceived>k__BackingField; //Field offset: 0x20
	private readonly long <TotalBytesToReceive>k__BackingField; //Field offset: 0x28

	public long BytesReceived
	{
		 get { } //Length: 8
	}

	public long TotalBytesToReceive
	{
		 get { } //Length: 8
	}

	internal DownloadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesReceived, long totalBytesToReceive) { }

	internal DownloadProgressChangedEventArgs() { }

	public long get_BytesReceived() { }

	public long get_TotalBytesToReceive() { }

}

