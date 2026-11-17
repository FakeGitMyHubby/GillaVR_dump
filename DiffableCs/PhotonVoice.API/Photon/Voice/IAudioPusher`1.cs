namespace Photon.Voice;

public interface IAudioPusher`1 : T, IEnumerator<Claim>
{

	public void SetCallback(Action<T[]> callback, ObjectFactory<T[], int> bufferFactory, int optimalFrameSize) { }

}

