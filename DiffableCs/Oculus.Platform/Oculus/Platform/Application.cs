namespace Oculus.Platform;

public static class Application
{

	public static Request<AppDownloadResult> CancelAppDownload() { }

	public static Request<AppDownloadProgressResult> CheckAppDownloadProgress() { }

	public static Request<InstalledApplicationList> GetInstalledApplications() { }

	public static Request<InstalledApplicationList> GetNextInstalledApplicationListPage(InstalledApplicationList list) { }

	public static Request<InstalledApplicationList> GetPreviousInstalledApplicationListPage(InstalledApplicationList list) { }

	public static Request<ApplicationVersion> GetVersion() { }

	public static Request<AppDownloadResult> InstallAppUpdateAndRelaunch(ApplicationOptions deeplink_options = null) { }

	public static Request<string> LaunchOtherApp(ulong appID, ApplicationOptions deeplink_options = null) { }

	public static Request<AppDownloadResult> StartAppDownload() { }

}

