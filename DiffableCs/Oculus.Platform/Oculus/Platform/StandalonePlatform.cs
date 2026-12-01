namespace Oculus.Platform;

public sealed class StandalonePlatform
{

	public StandalonePlatform() { }

	public Request<PlatformInitialize> AsyncInitialize(ulong appID, string accessToken) { }

	public Request<PlatformInitialize> AsyncInitializeWithAccessTokenAndOptions(string appId, string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions) { }

	public Request<PlatformInitialize> InitializeInEditor() { }

}

