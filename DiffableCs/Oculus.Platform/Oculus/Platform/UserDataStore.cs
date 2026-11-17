namespace Oculus.Platform;

public static class UserDataStore
{

	public static Request<UserDataStoreUpdateResponse> PrivateDeleteEntryByKey(ulong userId, string key) { }

	public static Request<Dictionary<string, string>> PrivateGetEntries(ulong userId) { }

	public static Request<Dictionary<string, string>> PrivateGetEntryByKey(ulong userId, string key) { }

	public static Request<UserDataStoreUpdateResponse> PrivateWriteEntry(ulong userId, string key, string value) { }

	public static Request<UserDataStoreUpdateResponse> PublicDeleteEntryByKey(ulong userId, string key) { }

	public static Request<Dictionary<string, string>> PublicGetEntries(ulong userId) { }

	public static Request<Dictionary<string, string>> PublicGetEntryByKey(ulong userId, string key) { }

	public static Request<UserDataStoreUpdateResponse> PublicWriteEntry(ulong userId, string key, string value) { }

}

