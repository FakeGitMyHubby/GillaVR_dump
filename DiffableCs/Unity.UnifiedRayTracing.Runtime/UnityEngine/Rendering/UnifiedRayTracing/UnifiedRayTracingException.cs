namespace UnityEngine.Rendering.UnifiedRayTracing;

public class UnifiedRayTracingException : Exception
{
	private UnifiedRayTracingError <errorCode>k__BackingField; //Field offset: 0x8C

	public UnifiedRayTracingError errorCode
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public UnifiedRayTracingException(string message, UnifiedRayTracingError errorCode) { }

	public UnifiedRayTracingError get_errorCode() { }

	private void set_errorCode(UnifiedRayTracingError value) { }

}

