namespace Liv.Lck.Core.Cosmetics;

public interface ILckCosmeticsCoordinator
{

	public event Action<LckAvailableCosmeticInfo> OnCosmeticAvailable
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

	public Task<Result<bool>> AnnouncePlayerPresenceForSessionAsync(string playerId, string sessionId) { }

	public Task<Result<bool>> GetUserCosmeticsForSessionAsync(IEnumerable<string> playerIds, string sessionId) { }

	public Task InitializeLocalCosmeticsAsync() { }

	[CompilerGenerated]
	public void remove_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

}

