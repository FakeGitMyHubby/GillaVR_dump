namespace Liv.Lck.Core.Cosmetics;

[Preserve]
public class NullLckCosmeticsCoordinator : T
{
	[CompilerGenerated]
	private Action<LckAvailableCosmeticInfo> OnCosmeticAvailable; //Field offset: 0x10

	public event Action<LckAvailableCosmeticInfo> OnCosmeticAvailable
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[Preserve]
	public NullLckCosmeticsCoordinator() { }

	[CompilerGenerated]
	public void add_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

	public Task<Result<bool>> AnnouncePlayerPresenceForSessionAsync(string playerId, string sessionId) { }

	public Task<Result<bool>> GetUserCosmeticsForSessionAsync(IEnumerable<string> playerIds, string sessionId) { }

	public Task InitializeLocalCosmeticsAsync() { }

	[CompilerGenerated]
	public void remove_OnCosmeticAvailable(Action<LckAvailableCosmeticInfo> value) { }

}

