namespace UnityEngine;

[NativeHeader("Runtime/Math/SphericalHarmonicsL2.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Shaders/ShaderPropertySheet.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
public sealed class MaterialPropertyBlock
{
	internal class QualityLevelRemovalScope
	{
		[CompilerGenerated]
		private int <qualityLevelIndexBeingRemoved>k__BackingField; //Field offset: 0x10

		public int qualityLevelIndexBeingRemoved
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		[CompilerGenerated]
		public int get_qualityLevelIndexBeingRemoved() { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public MaterialPropertyBlock() { }

	public void Clear() { }

	[NativeMethod(IsThreadSafe = True)]
	private void Clear(bool keepMemory) { }

	private static void Clear_Injected(nint _unity_self, bool keepMemory) { }

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Create", IsFreeFunction = True)]
	private static nint CreateImpl() { }

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Destroy", IsFreeFunction = True, IsThreadSafe = True)]
	private static void DestroyImpl(nint mpb) { }

	private void Dispose() { }

	protected override void Finalize() { }

	public Color GetColor(int nameID) { }

	[NativeMethod("GetColorFromScript", IsThreadSafe = True)]
	private Color GetColorImpl(int name) { }

	private static void GetColorImpl_Injected(nint _unity_self, int name, out Color ret) { }

	public Texture GetTexture(int nameID) { }

	[NativeMethod("GetTextureFromScript", IsThreadSafe = True)]
	private Texture GetTextureImpl(int name) { }

	private static nint GetTextureImpl_Injected(nint _unity_self, int name) { }

	public bool HasColor(int nameID) { }

	public bool HasTexture(int nameID) { }

	[NativeMethod("HasTextureFromScript")]
	private bool HasTextureImpl(int name) { }

	private static bool HasTextureImpl_Injected(nint _unity_self, int name) { }

	[NativeMethod("HasVectorFromScript")]
	private bool HasVectorImpl(int name) { }

	private static bool HasVectorImpl_Injected(nint _unity_self, int name) { }

	public void SetBuffer(int nameID, ComputeBuffer value) { }

	public void SetBuffer(string name, ComputeBuffer value) { }

	[NativeMethod("SetBufferFromScript", IsThreadSafe = True)]
	private void SetBufferImpl(int name, ComputeBuffer value) { }

	private static void SetBufferImpl_Injected(nint _unity_self, int name, nint value) { }

	public void SetColor(int nameID, Color value) { }

	public void SetColor(string name, Color value) { }

	[NativeMethod("SetColorFromScript", IsThreadSafe = True)]
	private void SetColorImpl(int name, Color value) { }

	private static void SetColorImpl_Injected(nint _unity_self, int name, in Color value) { }

	public void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	[NativeMethod("SetConstantBufferFromScript", IsThreadSafe = True)]
	private void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	private static void SetConstantBufferImpl_Injected(nint _unity_self, int name, nint value, int offset, int size) { }

	public void SetFloat(string name, float value) { }

	public void SetFloat(int nameID, float value) { }

	private void SetFloatArray(int name, float[] values, int count) { }

	public void SetFloatArray(string name, float[] values) { }

	[NativeMethod("SetFloatArrayFromScript", IsThreadSafe = True)]
	private void SetFloatArrayImpl(int name, float[] values, int count) { }

	private static void SetFloatArrayImpl_Injected(nint _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

	[NativeMethod("SetFloatFromScript", IsThreadSafe = True)]
	private void SetFloatImpl(int name, float value) { }

	private static void SetFloatImpl_Injected(nint _unity_self, int name, float value) { }

	public void SetInt(string name, int value) { }

	public void SetInt(int nameID, int value) { }

	public void SetInteger(int nameID, int value) { }

	[NativeMethod("SetIntFromScript", IsThreadSafe = True)]
	private void SetIntImpl(int name, int value) { }

	private static void SetIntImpl_Injected(nint _unity_self, int name, int value) { }

	public void SetMatrix(int nameID, Matrix4x4 value) { }

	public void SetMatrix(string name, Matrix4x4 value) { }

	public void SetMatrixArray(string name, Matrix4x4[] values) { }

	private void SetMatrixArray(int name, Matrix4x4[] values, int count) { }

	[NativeMethod("SetMatrixArrayFromScript", IsThreadSafe = True)]
	private void SetMatrixArrayImpl(int name, Matrix4x4[] values, int count) { }

	private static void SetMatrixArrayImpl_Injected(nint _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

	[NativeMethod("SetMatrixFromScript", IsThreadSafe = True)]
	private void SetMatrixImpl(int name, Matrix4x4 value) { }

	private static void SetMatrixImpl_Injected(nint _unity_self, int name, in Matrix4x4 value) { }

	[NativeMethod("SetRenderTextureFromScript", IsThreadSafe = True)]
	private void SetRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element) { }

	private static void SetRenderTextureImpl_Injected(nint _unity_self, int name, nint value, RenderTextureSubElement element) { }

	public void SetTexture(int nameID, RenderTexture value, RenderTextureSubElement element) { }

	public void SetTexture(int nameID, Texture value) { }

	public void SetTexture(string name, Texture value) { }

	[NativeMethod("SetTextureFromScript", IsThreadSafe = True)]
	private void SetTextureImpl(int name, Texture value) { }

	private static void SetTextureImpl_Injected(nint _unity_self, int name, nint value) { }

	public void SetVector(string name, Vector4 value) { }

	public void SetVector(int nameID, Vector4 value) { }

	public void SetVectorArray(string name, Vector4[] values) { }

	private void SetVectorArray(int name, Vector4[] values, int count) { }

	public void SetVectorArray(int nameID, Vector4[] values) { }

	[NativeMethod("SetVectorArrayFromScript", IsThreadSafe = True)]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count) { }

	private static void SetVectorArrayImpl_Injected(nint _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

	[NativeMethod("SetVectorFromScript", IsThreadSafe = True)]
	private void SetVectorImpl(int name, Vector4 value) { }

	private static void SetVectorImpl_Injected(nint _unity_self, int name, in Vector4 value) { }

}

