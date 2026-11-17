namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemRendererScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemRenderer.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[RequireComponent(typeof(Transform))]
public sealed class ParticleSystemRenderer : Renderer
{

	[NativeName("RenderAlignment")]
	public ParticleSystemRenderSpace alignment
	{
		 set { } //Length: 128
	}

	public bool enableGPUInstancing
	{
		 set { } //Length: 128
	}

	public float lengthScale
	{
		 set { } //Length: 136
	}

	public Mesh mesh
	{
		[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMesh", HasExplicitThis = True)]
		 get { } //Length: 148
		[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMesh", HasExplicitThis = True)]
		 set { } //Length: 180
	}

	public ParticleSystemMeshDistribution meshDistribution
	{
		 set { } //Length: 128
	}

	public ParticleSystemRenderMode renderMode
	{
		 set { } //Length: 128
	}

	public float velocityScale
	{
		 set { } //Length: 136
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMesh", HasExplicitThis = True)]
	public Mesh get_mesh() { }

	private static nint get_mesh_Injected(nint _unity_self) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMeshes", HasExplicitThis = True)]
	[RequiredByNativeCode]
	public int GetMeshes(out Mesh[] meshes) { }

	private static int GetMeshes_Injected(nint _unity_self, out Mesh[] meshes) { }

	public void set_alignment(ParticleSystemRenderSpace value) { }

	private static void set_alignment_Injected(nint _unity_self, ParticleSystemRenderSpace value) { }

	public void set_enableGPUInstancing(bool value) { }

	private static void set_enableGPUInstancing_Injected(nint _unity_self, bool value) { }

	public void set_lengthScale(float value) { }

	private static void set_lengthScale_Injected(nint _unity_self, float value) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMesh", HasExplicitThis = True)]
	public void set_mesh(Mesh value) { }

	private static void set_mesh_Injected(nint _unity_self, nint value) { }

	public void set_meshDistribution(ParticleSystemMeshDistribution value) { }

	private static void set_meshDistribution_Injected(nint _unity_self, ParticleSystemMeshDistribution value) { }

	public void set_renderMode(ParticleSystemRenderMode value) { }

	private static void set_renderMode_Injected(nint _unity_self, ParticleSystemRenderMode value) { }

	public void set_velocityScale(float value) { }

	private static void set_velocityScale_Injected(nint _unity_self, float value) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetActiveVertexStreams", HasExplicitThis = True)]
	public void SetActiveVertexStreams(List<ParticleSystemVertexStream> streams) { }

	private static void SetActiveVertexStreams_Injected(nint _unity_self, ref BlittableListWrapper streams) { }

	public void SetMeshes(Mesh[] meshes) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMeshes", HasExplicitThis = True)]
	public void SetMeshes(Mesh[] meshes, int size) { }

	private static void SetMeshes_Injected(nint _unity_self, Mesh[] meshes, int size) { }

}

