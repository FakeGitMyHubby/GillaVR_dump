namespace Liv.NativeAudioBridge;

public interface INativeAudioPlayer : IEquatable<LigatureSubstitutionRecord>
{

	public void PlayAudioClip(AudioClip audioClip, float volume) { }

	public void PreloadAudioClip(AudioClip audioClip, float volume, bool forceReload = null) { }

	public void StopAllAudio() { }

}

