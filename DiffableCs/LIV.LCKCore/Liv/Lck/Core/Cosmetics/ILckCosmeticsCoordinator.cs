namespace Liv.Lck.Core.Cosmetics;

public interface ILckCosmeticsCoordinator
{

	public event Action<LckAvailableCosmeticInfo> OnCosmeticAvailable
	{
		 add { } //Length: 0
		 remove { } //Length: 0
	}

	public void add_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

	public Task<Result<bool>> AnnouncePlayerPresenceForSessionAsync(string playerId, string sessionId) { }

	public Task<Result<bool>> GetUserCosmeticsForSessionAsync(IEnumerable<string> playerIds, string sessionId) { }

	public Task InitializeLocalCosmeticsAsync() { }

	public void remove_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

}

