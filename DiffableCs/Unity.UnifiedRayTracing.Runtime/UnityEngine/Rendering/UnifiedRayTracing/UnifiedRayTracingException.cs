namespace UnityEngine.Rendering.UnifiedRayTracing;

public class UnifiedRayTracingException : Exception
{
	[CompilerGenerated]
	private UnifiedRayTracingError <errorCode>k__BackingField; //Field offset: 0x8C

	public UnifiedRayTracingError errorCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public UnifiedRayTracingException(string message, UnifiedRayTracingError errorCode) { }

	[CompilerGenerated]
	public UnifiedRayTracingError get_errorCode() { }

	[CompilerGenerated]
	private void set_errorCode(UnifiedRayTracingError value) { }

}

