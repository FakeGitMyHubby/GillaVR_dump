namespace Liv.Lck.Core.Cosmetics;

public class NullLckCosmeticsCoordinator : PlayFabRequestEvent<PurchaseInventoryItemsRequest>
{
	private Action<LckAvailableCosmeticInfo> OnCosmeticAvailable; //Field offset: 0x10

	public event Action<LckAvailableCosmeticInfo> OnCosmeticAvailable
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public NullLckCosmeticsCoordinator() { }

	public void add_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

	public Task<Result<bool>> AnnouncePlayerPresenceForSessionAsync(string playerId, string sessionId) { }

	public Task<Result<bool>> GetUserCosmeticsForSessionAsync(IEnumerable<string> playerIds, string sessionId) { }

	public Task InitializeLocalCosmeticsAsync() { }

	public void remove_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

}

