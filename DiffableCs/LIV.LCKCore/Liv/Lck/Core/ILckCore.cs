namespace Liv.Lck.Core;

public interface ILckCore
{

	public Task<Result<bool>> CheckLoginCompletedAsync() { }

	public string GetLastStreamingError() { }

	public Task<Result<float>> GetRemainingBackoffTimeSeconds() { }

	public Task<Result<bool>> HasUserConfiguredStreaming() { }

	public Task<Result<bool>> IsUserSubscribed() { }

	public Task<Result<string>> StartLoginAttemptAsync() { }

}

