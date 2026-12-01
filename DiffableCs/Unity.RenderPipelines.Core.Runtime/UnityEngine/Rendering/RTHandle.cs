namespace UnityEngine.Rendering;

public class RTHandle
{
	internal RTHandleSystem m_Owner; //Field offset: 0x10
	internal RenderTexture m_RT; //Field offset: 0x18
	internal Texture m_ExternalTexture; //Field offset: 0x20
	internal RenderTargetIdentifier m_NameID; //Field offset: 0x28
	internal bool m_EnableMSAA; //Field offset: 0x50
	internal bool m_EnableRandomWrite; //Field offset: 0x51
	internal bool m_EnableHWDynamicScale; //Field offset: 0x52
	internal bool m_RTHasOwnership; //Field offset: 0x53
	internal string m_Name; //Field offset: 0x58
	internal bool m_UseCustomHandleScales; //Field offset: 0x60
	internal RTHandleProperties m_CustomHandleProperties; //Field offset: 0x64
	private Vector2 <scaleFactor>k__BackingField; //Field offset: 0x94
	internal ScaleFunc scaleFunc; //Field offset: 0xA0
	private bool <useScaling>k__BackingField; //Field offset: 0xA8
	private Vector2Int <referenceSize>k__BackingField; //Field offset: 0xAC

	public Texture externalTexture
	{
		 get { } //Length: 8
	}

	public bool isMSAAEnabled
	{
		 get { } //Length: 8
	}

	public string name
	{
		 get { } //Length: 8
	}

	public RenderTargetIdentifier nameID
	{
		 get { } //Length: 24
	}

	public Vector2Int referenceSize
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public RenderTexture rt
	{
		 get { } //Length: 8
	}

	public RTHandleProperties rtHandleProperties
	{
		 get { } //Length: 60
	}

	public Vector2 scaleFactor
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool useScaling
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal RTHandle(RTHandleSystem owner) { }

	public void ClearCustomHandleProperties() { }

	public void CopyToFastMemory(CommandBuffer cmd, float residencyFraction = null, FastMemoryFlags flags = null) { }

	public Texture get_externalTexture() { }

	public bool get_isMSAAEnabled() { }

	public string get_name() { }

	public RenderTargetIdentifier get_nameID() { }

	public Vector2Int get_referenceSize() { }

	public RenderTexture get_rt() { }

	public RTHandleProperties get_rtHandleProperties() { }

	public Vector2 get_scaleFactor() { }

	public bool get_useScaling() { }

	public int GetInstanceID() { }

	public Vector2Int GetScaledSize() { }

	public Vector2Int GetScaledSize(Vector2Int refSize) { }

	public ulong GetUniqueID() { }

	public static RenderTargetIdentifier op_Implicit(RTHandle handle) { }

	public static Texture op_Implicit(RTHandle handle) { }

	public static RenderTexture op_Implicit(RTHandle handle) { }

	public void Release() { }

	internal void set_referenceSize(Vector2Int value) { }

	internal void set_scaleFactor(Vector2 value) { }

	internal void set_useScaling(bool value) { }

	public void SetCustomHandleProperties(in RTHandleProperties properties) { }

	internal void SetRenderTexture(RenderTexture rt, bool transferOwnership = null) { }

	internal void SetTexture(Texture tex) { }

	internal void SetTexture(RenderTargetIdentifier tex) { }

	public void SwitchOutFastMemory(CommandBuffer cmd, bool copyContents = null) { }

	public void SwitchToFastMemory(CommandBuffer cmd, float residencyFraction = null, FastMemoryFlags flags = null, bool copyContents = null) { }

}

