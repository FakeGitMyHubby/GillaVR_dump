namespace UnityEngine.Audio;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixerPlayable.bindings.h")]
[NativeHeader("Modules/Audio/Public/Director/AudioMixerPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AudioMixerPlayableBindings", 2)]
public struct AudioMixerPlayable : IEquatable<T>
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(AudioMixerPlayable other) { }

	public PlayableHandle GetHandle() { }

}

