namespace UnityEngine;

public struct IntegrationInfo
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_Desc>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_IntegrationVersion>e__FixedBuffer
	{
		public ushort FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_Joints>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_Name>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[Flags]
	internal enum SupportedUnityFeatures : int
	{
		None = null,
		DynamicsSupport = null,
		SDKVisualDebuggerSupport = null,
		ArticulationSupport = null,
		ImmediateModeSupport = null,
		VehicleSupport = null,
		CharacterControllerSupport = null,
	}

	private readonly uint m_Id; //Field offset: 0x0
	[FixedBuffer(typeof(ushort), 3)]
	private <m_IntegrationVersion>e__FixedBuffer m_IntegrationVersion; //Field offset: 0x4
	[FixedBuffer(typeof(ushort), 3)]
	private <m_SdkVersion>e__FixedBuffer m_SdkVersion; //Field offset: 0xA
	private readonly SupportedUnityFeatures m_Features; //Field offset: 0x10
	[FixedBuffer(typeof(byte), 16)]
	private <m_Name>e__FixedBuffer m_Name; //Field offset: 0x14
	[FixedBuffer(typeof(byte), 220)]
	private <m_Desc>e__FixedBuffer m_Desc; //Field offset: 0x24
	private IntegrationLimits m_Limit; //Field offset: 0x100

	public uint id
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public bool isFallback
	{
		 get { } //Length: 24
	}

	[IsReadOnly]
	public uint get_id() { }

	public bool get_isFallback() { }

}

