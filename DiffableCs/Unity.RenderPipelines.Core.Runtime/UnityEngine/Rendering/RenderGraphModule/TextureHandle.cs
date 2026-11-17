namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("Texture ({handle.index})")]
[IsReadOnly]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public struct TextureHandle : T9
{
	private static TextureHandle s_NullHandle; //Field offset: 0x0
	internal readonly ResourceHandle handle; //Field offset: 0x0
	private readonly bool builtin; //Field offset: 0xC

	public static TextureHandle nullHandle
	{
		 get { } //Length: 88
	}

	private static TextureHandle() { }

	internal TextureHandle(in ResourceHandle h) { }

	internal TextureHandle(int handle, bool shared = null, bool builtin = null) { }

	public bool Equals(TextureHandle other) { }

	public override bool Equals(object obj) { }

	public static TextureHandle get_nullHandle() { }

	public TextureDesc GetDescriptor(RenderGraph renderGraph) { }

	public override int GetHashCode() { }

	internal bool IsBuiltin() { }

	public bool IsValid() { }

	public static bool op_Equality(TextureHandle lhs, TextureHandle rhs) { }

	public static RenderTargetIdentifier op_Implicit(TextureHandle texture) { }

	public static Texture op_Implicit(TextureHandle texture) { }

	public static RenderTexture op_Implicit(TextureHandle texture) { }

	public static RTHandle op_Implicit(TextureHandle texture) { }

	public static bool op_Inequality(TextureHandle lhs, TextureHandle rhs) { }

}

