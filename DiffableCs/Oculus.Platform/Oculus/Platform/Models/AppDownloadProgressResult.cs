namespace Oculus.Platform.Models;

public class AppDownloadProgressResult
{
	private long <DownloadBytes>k__BackingField; //Field offset: 0x10
	private long <DownloadedBytes>k__BackingField; //Field offset: 0x18
	private AppStatus <StatusCode>k__BackingField; //Field offset: 0x20

	public long DownloadBytes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long DownloadedBytes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AppStatus StatusCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AppDownloadProgressResult() { }

	public long get_DownloadBytes() { }

	public long get_DownloadedBytes() { }

	public AppStatus get_StatusCode() { }

	public void set_DownloadBytes(long value) { }

	public void set_DownloadedBytes(long value) { }

	public void set_StatusCode(AppStatus value) { }

	public string ToJson() { }

}

