namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Camera//Director/CameraPlayable.h")]
[NativeHeader("Runtime/Export/Director/CameraPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("CameraPlayableBindings", 2)]
public struct CameraPlayable : AlignOfHelper<UnsafeList<GPUComponentHandle>>
{
	private PlayableHandle m_Handle; //Field offset: 0x0

	public bool Equals(CameraPlayable other) { }

	public PlayableHandle GetHandle() { }

}

