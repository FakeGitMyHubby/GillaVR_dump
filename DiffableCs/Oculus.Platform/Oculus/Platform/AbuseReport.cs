namespace Oculus.Platform;

public static class AbuseReport
{

	public static Request<LaunchReportFlowResult> LaunchAdvancedReportFlow(string contentId, AdvancedAbuseReportOptions abuseReportOptions = null) { }

	public static Request ReportRequestHandled(ReportRequestResponse response) { }

	public static void SetReportButtonPressedNotificationCallback(Callback<string> callback) { }

}

