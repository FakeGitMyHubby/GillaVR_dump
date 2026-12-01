namespace UnityEngine.Rendering;

public class BaseCommandBuffer
{
	protected internal CommandBuffer m_WrappedCommandBuffer; //Field offset: 0x10
	internal RenderGraphPass m_ExecutingPass; //Field offset: 0x18

	public string name
	{
		 get { } //Length: 24
	}

	public int sizeInBytes
	{
		 get { } //Length: 24
	}

	internal BaseCommandBuffer(CommandBuffer wrapped, RenderGraphPass executingPass, bool isAsync) { }

	public string get_name() { }

	public int get_sizeInBytes() { }

	protected internal void ThrowIfGlobalStateNotAllowed() { }

	protected internal void ThrowIfRasterNotAllowed() { }

	protected internal void ValidateTextureHandle(in TextureHandle h) { }

	protected internal void ValidateTextureHandleRead(in TextureHandle h) { }

	protected internal void ValidateTextureHandleWrite(in TextureHandle h) { }

}

