namespace UnityEngine.Rendering.Universal;

public struct RenderTargetHandle
{
	public static readonly RenderTargetHandle CameraTarget; //Field offset: 0x0
	private int <id>k__BackingField; //Field offset: 0x0
	private RenderTargetIdentifier <rtid>k__BackingField; //Field offset: 0x8

	public int id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private RenderTargetIdentifier rtid
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	private static RenderTargetHandle() { }

	public RenderTargetHandle(RenderTargetIdentifier renderTargetIdentifier) { }

	public RenderTargetHandle(RTHandle rtHandle) { }

	public override bool Equals(object obj) { }

	public bool Equals(RenderTargetHandle other) { }

	public int get_id() { }

	private RenderTargetIdentifier get_rtid() { }

	internal static RenderTargetHandle GetCameraTarget(ref CameraData cameraData) { }

	public override int GetHashCode() { }

	public bool HasInternalRenderTargetId() { }

	public RenderTargetIdentifier Identifier() { }

	public void Init(RenderTargetIdentifier renderTargetIdentifier) { }

	public void Init(string shaderProperty) { }

	public static bool op_Equality(RenderTargetHandle c1, RenderTargetHandle c2) { }

	public static bool op_Inequality(RenderTargetHandle c1, RenderTargetHandle c2) { }

	public void set_id(int value) { }

	private void set_rtid(RenderTargetIdentifier value) { }

}

