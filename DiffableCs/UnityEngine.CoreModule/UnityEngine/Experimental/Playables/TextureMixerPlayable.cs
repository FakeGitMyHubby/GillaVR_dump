namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Graphics/Director/TextureMixerPlayable.h")]
[NativeHeader("Runtime/Export/Director/TextureMixerPlayable.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("TextureMixerPlayableBindings", 2)]
public struct TextureMixerPlayable : AlignOfHelper<UnsafeList<GPUDrivenMaterialData>>
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(TextureMixerPlayable other) { }

	public PlayableHandle GetHandle() { }

}

