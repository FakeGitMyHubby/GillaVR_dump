namespace PlayFab;

public class PlayFabException : Exception
{
	public readonly PlayFabExceptionCode Code; //Field offset: 0x8C

	public PlayFabException(PlayFabExceptionCode code, string message) { }

}

