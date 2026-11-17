namespace Oculus.Platform;

public static class Leaderboards
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<ulong, string> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <SendInvites>b__7_0(ulong id) { }

	}


	public static Request<LeaderboardList> Get(string leaderboardName) { }

	public static Request<LeaderboardEntryList> GetEntries(string leaderboardName, int limit, LeaderboardFilterType filter, LeaderboardStartAt startAt) { }

	public static Request<LeaderboardEntryList> GetEntriesAfterRank(string leaderboardName, int limit, ulong afterRank) { }

	public static Request<LeaderboardEntryList> GetEntriesByIds(string leaderboardName, int limit, LeaderboardStartAt startAt, ulong[] userIDs) { }

	public static Request<LeaderboardEntryList> GetNextEntries(LeaderboardEntryList list) { }

	public static Request<LeaderboardList> GetNextLeaderboardListPage(LeaderboardList list) { }

	public static Request<LeaderboardEntryList> GetPreviousEntries(LeaderboardEntryList list) { }

	public static Request<LeaderboardList> GetPreviousLeaderboardListPage(LeaderboardList list) { }

	public static Request ResetEntries(string leaderboardName) { }

	public static Request<bool> WriteEntry(string leaderboardName, long score, byte[] extraData = null, Nullable<bool> forceUpdate = null) { }

	public static Request<bool> WriteEntryWithSupplementaryMetric(string leaderboardName, long score, long supplementaryMetric, byte[] extraData = null, Nullable<bool> forceUpdate = null) { }

}

