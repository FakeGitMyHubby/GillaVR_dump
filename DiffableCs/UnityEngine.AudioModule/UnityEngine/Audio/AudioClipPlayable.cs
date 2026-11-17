namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioClipPlayable.bindings.h")]
[NativeHeader("Modules/Audio/Public/Director/AudioClipPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AudioClipPlayableBindings", 2)]
public struct AudioClipPlayable : T
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(AudioClipPlayable other) { }

	public PlayableHandle GetHandle() { }

}

