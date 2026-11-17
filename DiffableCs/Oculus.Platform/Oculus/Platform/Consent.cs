namespace Oculus.Platform;

public static class Consent
{

	public static Request<ConsentStatusResult[]> GetConsentStatus(string consentFlowName, string version = null, Dictionary<string, string> extraParams = null) { }

	public static Request<ConsentLaunchResult> LaunchConsentIfRequired(string consentFlowName, string version = null, Dictionary<string, string> extraParams = null) { }

}

