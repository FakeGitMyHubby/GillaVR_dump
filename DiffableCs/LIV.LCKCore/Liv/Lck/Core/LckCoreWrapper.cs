namespace Liv.Lck.Core;

public class LckCoreWrapper : PlayFabRequestEvent<PublishDraftItemRequest>
{

	public LckCoreWrapper() { }

	private Task<Result<bool>> Liv.Lck.Core.ILckCore.CheckLoginCompletedAsync() { }

	private string Liv.Lck.Core.ILckCore.GetLastStreamingError() { }

	private Task<Result<float>> Liv.Lck.Core.ILckCore.GetRemainingBackoffTimeSeconds() { }

	private Task<Result<bool>> Liv.Lck.Core.ILckCore.HasUserConfiguredStreaming() { }

	private Task<Result<bool>> Liv.Lck.Core.ILckCore.IsUserSubscribed() { }

	private Task<Result<string>> Liv.Lck.Core.ILckCore.StartLoginAttemptAsync() { }

}

