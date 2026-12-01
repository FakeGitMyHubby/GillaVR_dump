namespace Liv.NativeAudioBridge.Android;

public class NativeAudioPlayerAndroid : PlayFabRequestEvent<ReportPlayerClientRequest>, T
{
	private AndroidJavaObject _javaNativeAudioBridgeClass; //Field offset: 0x10

	public NativeAudioPlayerAndroid() { }

	public void Dispose() { }

	private AndroidJavaObject GetJavaNativeAudioBridgeClass() { }

	private void PlayAudio(string key) { }

	public void PlayAudioClip(AudioClip audioClip, float volume = null) { }

	public void PreloadAudioClip(AudioClip audioClip, float volume, bool forceReload) { }

	public void StopAllAudio() { }

}

