namespace UnityEngine.Rendering.Universal;

internal sealed class MotionVectorsPersistentData
{
	private const int k_MaxViewPerPass = null; //Field offset: 0x0
	private const int k_EyeCount = null; //Field offset: 0x0
	private Matrix4x4[] m_stagingMatrixArray; //Field offset: 0x10
	private int m_numPreviousViews; //Field offset: 0x18
	private readonly Matrix4x4[] m_Projection; //Field offset: 0x20
	private readonly Matrix4x4[] m_View; //Field offset: 0x28
	private readonly Matrix4x4[] m_ViewProjection; //Field offset: 0x30
	private readonly Matrix4x4[] m_PreviousProjection; //Field offset: 0x38
	private readonly Matrix4x4[] m_PreviousView; //Field offset: 0x40
	private readonly Matrix4x4[] m_PreviousViewProjection; //Field offset: 0x48
	private readonly Matrix4x4[] m_PreviousPreviousProjection; //Field offset: 0x50
	private readonly Matrix4x4[] m_PreviousPreviousView; //Field offset: 0x58
	private readonly int[] m_LastFrameIndex; //Field offset: 0x60
	private readonly float[] m_PrevAspectRatio; //Field offset: 0x68
	private float m_deltaTime; //Field offset: 0x70
	private float m_lastDeltaTime; //Field offset: 0x74
	private Vector3 m_worldSpaceCameraPos; //Field offset: 0x78
	private Vector3 m_previousWorldSpaceCameraPos; //Field offset: 0x84
	private Vector3 m_previousPreviousWorldSpaceCameraPos; //Field offset: 0x90

	internal float deltaTime
	{
		 get { } //Length: 8
	}

	internal float lastDeltaTime
	{
		 get { } //Length: 8
	}

	internal int lastFrameIndex
	{
		 get { } //Length: 40
	}

	internal Matrix4x4[] previousPreviousProjectionStereo
	{
		 get { } //Length: 8
	}

	internal Matrix4x4[] previousPreviousViewStereo
	{
		 get { } //Length: 8
	}

	internal Vector3 previousPreviousWorldSpaceCameraPos
	{
		 get { } //Length: 12
	}

	internal Matrix4x4[] previousProjectionStereo
	{
		 get { } //Length: 8
	}

	internal Matrix4x4 previousViewProjection
	{
		 get { } //Length: 52
	}

	internal Matrix4x4[] previousViewProjectionStereo
	{
		 get { } //Length: 8
	}

	internal Matrix4x4[] previousViewStereo
	{
		 get { } //Length: 8
	}

	internal Vector3 previousWorldSpaceCameraPos
	{
		 get { } //Length: 12
	}

	internal Matrix4x4[] projectionStereo
	{
		 get { } //Length: 8
	}

	internal Matrix4x4[] stagingMatrixStereo
	{
		 get { } //Length: 8
	}

	internal Matrix4x4 viewProjection
	{
		 get { } //Length: 52
	}

	internal Matrix4x4[] viewProjectionStereo
	{
		 get { } //Length: 8
	}

	internal Matrix4x4[] viewStereo
	{
		 get { } //Length: 8
	}

	internal Vector3 worldSpaceCameraPos
	{
		 get { } //Length: 12
	}

	internal MotionVectorsPersistentData() { }

	internal float get_deltaTime() { }

	internal float get_lastDeltaTime() { }

	internal int get_lastFrameIndex() { }

	internal Matrix4x4[] get_previousPreviousProjectionStereo() { }

	internal Matrix4x4[] get_previousPreviousViewStereo() { }

	internal Vector3 get_previousPreviousWorldSpaceCameraPos() { }

	internal Matrix4x4[] get_previousProjectionStereo() { }

	internal Matrix4x4 get_previousViewProjection() { }

	internal Matrix4x4[] get_previousViewProjectionStereo() { }

	internal Matrix4x4[] get_previousViewStereo() { }

	internal Vector3 get_previousWorldSpaceCameraPos() { }

	internal Matrix4x4[] get_projectionStereo() { }

	internal Matrix4x4[] get_stagingMatrixStereo() { }

	internal Matrix4x4 get_viewProjection() { }

	internal Matrix4x4[] get_viewProjectionStereo() { }

	internal Matrix4x4[] get_viewStereo() { }

	internal Vector3 get_worldSpaceCameraPos() { }

	private static int GetXRMultiPassId(XRPass xr) { }

	public void Reset() { }

	public void SetGlobalMotionMatrices(RasterCommandBuffer cmd, XRPass xr) { }

	public void Update(UniversalCameraData cameraData) { }

}

