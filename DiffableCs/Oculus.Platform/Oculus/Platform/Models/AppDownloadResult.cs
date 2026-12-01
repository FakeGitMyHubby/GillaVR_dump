namespace Oculus.Platform.Models;

public class AppDownloadResult
{
	private AppInstallResult <AppInstallResult>k__BackingField; //Field offset: 0x10
	private long <Timestamp>k__BackingField; //Field offset: 0x18

	public AppInstallResult AppInstallResult
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long Timestamp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AppDownloadResult() { }

	public AppInstallResult get_AppInstallResult() { }

	public long get_Timestamp() { }

	public void set_AppInstallResult(AppInstallResult value) { }

	public void set_Timestamp(long value) { }

	public string ToJson() { }

}

