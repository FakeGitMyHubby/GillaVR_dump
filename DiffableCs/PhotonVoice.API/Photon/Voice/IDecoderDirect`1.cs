namespace Photon.Voice;

public interface IDecoderDirect`1 : T, PlayFabRequestEvent<CancelMatchmakingTicketRequest>
{

	public Action<I> Output
	{
		 set { } //Length: 0
	}

	public void set_Output(Action<I> value) { }

}

