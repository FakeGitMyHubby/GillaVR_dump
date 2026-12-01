namespace Photon.Voice;

public interface IEncoderDirectImage : T, PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest>, T
{

	public ImageFormat ImageFormat
	{
		 get { } //Length: 0
	}

	public ImageFormat get_ImageFormat() { }

}

