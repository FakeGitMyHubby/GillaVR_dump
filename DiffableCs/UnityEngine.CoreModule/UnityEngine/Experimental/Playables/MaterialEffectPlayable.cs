namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Export/Director/MaterialEffectPlayable.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Shaders/Director/MaterialEffectPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("MaterialEffectPlayableBindings", 2)]
public struct MaterialEffectPlayable : T
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(MaterialEffectPlayable other) { }

	public PlayableHandle GetHandle() { }

}

