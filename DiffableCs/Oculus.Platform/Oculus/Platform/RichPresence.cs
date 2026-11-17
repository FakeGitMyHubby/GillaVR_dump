namespace Oculus.Platform;

public static class RichPresence
{

	public static Request Clear() { }

	public static Request<DestinationList> GetDestinations() { }

	public static Request<DestinationList> GetNextDestinationListPage(DestinationList list) { }

	public static Request<DestinationList> GetPreviousDestinationListPage(DestinationList list) { }

	public static Request Set(RichPresenceOptions richPresenceOptions) { }

	public static Request SetDestination(string apiName) { }

	public static Request SetIsJoinable(bool isJoinable) { }

	public static Request SetLobbySession(string id) { }

	public static Request SetMatchSession(string id) { }

}

