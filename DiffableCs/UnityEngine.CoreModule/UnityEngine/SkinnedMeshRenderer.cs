namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/SkinnedMeshRenderer.h")]
[RequiredByNativeCode]
public class SkinnedMeshRenderer : Renderer
{

	public Transform[] bones
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public SkinQuality quality
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Transform rootBone
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	[NativeProperty("Mesh")]
	public Mesh sharedMesh
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	[NativeProperty("SkinnedMeshMotionVectors")]
	public bool skinnedMotionVectors
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool updateWhenOffscreen
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public SkinnedMeshRenderer() { }

	public void BakeMesh(Mesh mesh, bool useScale) { }

	private static void BakeMesh_Injected(nint _unity_self, nint mesh, bool useScale) { }

	public Transform[] get_bones() { }

	private static Transform[] get_bones_Injected(nint _unity_self) { }

	public SkinQuality get_quality() { }

	private static SkinQuality get_quality_Injected(nint _unity_self) { }

	public Transform get_rootBone() { }

	private static nint get_rootBone_Injected(nint _unity_self) { }

	public Mesh get_sharedMesh() { }

	private static nint get_sharedMesh_Injected(nint _unity_self) { }

	public bool get_skinnedMotionVectors() { }

	private static bool get_skinnedMotionVectors_Injected(nint _unity_self) { }

	public bool get_updateWhenOffscreen() { }

	private static bool get_updateWhenOffscreen_Injected(nint _unity_self) { }

	public float GetBlendShapeWeight(int index) { }

	private static float GetBlendShapeWeight_Injected(nint _unity_self, int index) { }

	public void set_bones(Transform[] value) { }

	private static void set_bones_Injected(nint _unity_self, Transform[] value) { }

	public void set_quality(SkinQuality value) { }

	private static void set_quality_Injected(nint _unity_self, SkinQuality value) { }

	public void set_rootBone(Transform value) { }

	private static void set_rootBone_Injected(nint _unity_self, nint value) { }

	public void set_sharedMesh(Mesh value) { }

	private static void set_sharedMesh_Injected(nint _unity_self, nint value) { }

	public void set_skinnedMotionVectors(bool value) { }

	private static void set_skinnedMotionVectors_Injected(nint _unity_self, bool value) { }

	public void set_updateWhenOffscreen(bool value) { }

	private static void set_updateWhenOffscreen_Injected(nint _unity_self, bool value) { }

	public void SetBlendShapeWeight(int index, float value) { }

	private static void SetBlendShapeWeight_Injected(nint _unity_self, int index, float value) { }

}

