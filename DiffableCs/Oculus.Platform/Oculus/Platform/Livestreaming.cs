namespace Oculus.Platform;

public static class Livestreaming
{

	public static Request<LivestreamingApplicationStatus> IsAllowedForApplication(string packageName) { }

	public static void SetStatusChangeNotificationCallback(Callback<LivestreamingStatus> callback) { }

	public static Request<LivestreamingStartResult> StartPartyStream() { }

	public static Request<LivestreamingStartResult> StartStream(LivestreamingAudience audience, LivestreamingMicrophoneStatus micStatus) { }

	public static Request StopPartyStream() { }

	public static Request<LivestreamingVideoStats> StopStream() { }

	public static Request UpdateMicStatus(LivestreamingMicrophoneStatus micStatus) { }

}

