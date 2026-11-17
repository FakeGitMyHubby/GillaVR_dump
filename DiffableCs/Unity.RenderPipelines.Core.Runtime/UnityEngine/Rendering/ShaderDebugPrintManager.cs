namespace UnityEngine.Rendering;

public sealed class ShaderDebugPrintManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal float <.cctor>b__15_0(float value, float other) { }

		internal float <.cctor>b__15_1(float value, float other) { }

		internal float <.cctor>b__15_2(float value, float other) { }

		internal float <.cctor>b__15_3(float value, float other) { }

		internal float <.cctor>b__15_4(float value, float other) { }

		internal float <.cctor>b__15_5(float value, float other) { }

	}

	private static class Profiling
	{
		public static readonly ProfilingSampler BufferReadComplete; //Field offset: 0x0

		private static Profiling() { }

	}

	private static readonly ShaderDebugPrintManager s_Instance; //Field offset: 0x0
	private const int k_FramesInFlight = null; //Field offset: 0x0
	private const int k_MaxBufferElements = null; //Field offset: 0x0
	private const uint k_TypeHasTag = null; //Field offset: 0x0
	private static readonly int m_ShaderPropertyIDInputMouse; //Field offset: 0x8
	private static readonly int m_ShaderPropertyIDInputFrame; //Field offset: 0xC
	private static readonly int m_shaderDebugOutputData; //Field offset: 0x10
	private List<GraphicsBuffer> m_OutputBuffers; //Field offset: 0x10
	private List<AsyncGPUReadbackRequest> m_ReadbackRequests; //Field offset: 0x18
	private Action<AsyncGPUReadbackRequest> m_BufferReadCompleteAction; //Field offset: 0x20
	private int m_FrameCounter; //Field offset: 0x28
	private bool m_FrameCleared; //Field offset: 0x2C
	private string m_OutputLine; //Field offset: 0x30
	private Action<string> m_OutputAction; //Field offset: 0x38

	public static ShaderDebugPrintManager instance
	{
		 get { } //Length: 88
	}

	public Action<string> outputAction
	{
		 set { } //Length: 8
	}

	public string outputLine
	{
		 get { } //Length: 8
	}

	private static ShaderDebugPrintManager() { }

	private ShaderDebugPrintManager() { }

	private void BufferReadComplete(AsyncGPUReadbackRequest request) { }

	private void ClearShaderDebugPrintBuffer() { }

	private int DebugValueTypeToElemSize(DebugValueType type) { }

	public void DefaultOutput(string line) { }

	public void EndFrame() { }

	public static ShaderDebugPrintManager get_instance() { }

	public string get_outputLine() { }

	public void PrintImmediate() { }

	public void set_outputAction(Action<string> value) { }

	public void SetShaderDebugPrintBindings(CommandBuffer cmd) { }

	public void SetShaderDebugPrintInputConstants(CommandBuffer cmd, ShaderDebugPrintInput input) { }

}

