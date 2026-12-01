namespace UnityEngine;

public sealed class GL
{

	public static bool invertCulling
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static Matrix4x4 modelview
	{
		 set { } //Length: 76
	}

	public static bool wireframe
	{
		 get { } //Length: 40
	}

	public static void Begin(int mode) { }

	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor) { }

	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	public static void Color(Color c) { }

	public static void End() { }

	public static void Flush() { }

	public static bool get_invertCulling() { }

	public static bool get_wireframe() { }

	public static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 proj, bool renderIntoTexture) { }

	private static void GetGPUProjectionMatrix_Injected(in Matrix4x4 proj, bool renderIntoTexture, out Matrix4x4 ret) { }

	private static void GLClear(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	private static void GLClear_Injected(bool clearDepth, bool clearColor, in Color backgroundColor, float depth) { }

	private static void GLLoadPixelMatrixScript(float left, float right, float bottom, float top) { }

	private static void ImmediateColor(float r, float g, float b, float a) { }

	public static void LoadPixelMatrix(float left, float right, float bottom, float top) { }

	public static void LoadProjectionMatrix(Matrix4x4 mat) { }

	private static void LoadProjectionMatrix_Injected(in Matrix4x4 mat) { }

	public static void MultiTexCoord2(int unit, float x, float y) { }

	public static void MultiTexCoord3(int unit, float x, float y, float z) { }

	public static void set_invertCulling(bool value) { }

	public static void set_modelview(Matrix4x4 value) { }

	private static void SetViewMatrix(Matrix4x4 m) { }

	private static void SetViewMatrix_Injected(in Matrix4x4 m) { }

	public static void TexCoord2(float x, float y) { }

	public static void TexCoord3(float x, float y, float z) { }

	public static void Vertex3(float x, float y, float z) { }

	public static void Viewport(Rect pixelRect) { }

	private static void Viewport_Injected(in Rect pixelRect) { }

}

