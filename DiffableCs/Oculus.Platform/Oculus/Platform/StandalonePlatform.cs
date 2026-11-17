namespace Oculus.Platform;

[Obsolete("StandalonePlatform is deprecated. Use Core.Initialize() or Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
public sealed class StandalonePlatform
{

	public StandalonePlatform() { }

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	public Request<PlatformInitialize> AsyncInitialize(ulong appID, string accessToken) { }

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	public Request<PlatformInitialize> AsyncInitializeWithAccessTokenAndOptions(string appId, string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions) { }

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	public Request<PlatformInitialize> InitializeInEditor() { }

}

