namespace Liv.NGFX;

public class NI
{

	public NI() { }

	public static uint AllocResource(nint resource_ctx) { }

	public static nint GetPluginEventFunction() { }

	public static nint ngfx_create_context() { }

	public static void ngfx_destroy_context(nint ctx) { }

	public static int ngfx_get_graphics_api() { }

	public static void SetGlobalLogLevel(LogLevel level, bool enableGLMessages) { }

}

