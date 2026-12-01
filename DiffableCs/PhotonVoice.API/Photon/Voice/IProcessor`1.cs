namespace Photon.Voice;

public interface IProcessor`1 : PlayFabRequestEvent<CancelServerBackfillTicketRequest>
{

	public B[] Process(B[] buf) { }

}

