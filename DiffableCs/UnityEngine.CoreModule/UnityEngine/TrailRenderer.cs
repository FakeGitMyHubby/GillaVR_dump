namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/TrailRenderer.h")]
public sealed class TrailRenderer : Renderer
{

	public bool emitting
	{
		 set { } //Length: 128
	}

	public TrailRenderer() { }

	public void Clear() { }

	private static void Clear_Injected(nint _unity_self) { }

	public void set_emitting(bool value) { }

	private static void set_emitting_Injected(nint _unity_self, bool value) { }

}

