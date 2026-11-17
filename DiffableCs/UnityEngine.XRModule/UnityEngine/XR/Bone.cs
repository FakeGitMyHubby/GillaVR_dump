namespace UnityEngine.XR;

[NativeConditional("ENABLE_VR")]
[NativeHeader("Modules/XR/XRPrefix.h")]
[NativeHeader("XRScriptingClasses.h")]
[NativeHeader("Modules/XR/Subsystems/Input/Public/XRInputDevices.h")]
[RequiredByNativeCode]
[StaticAccessor("XRInputDevices::Get()", 0)]
public struct Bone : IEquatable<T>
{
	private ulong m_DeviceId; //Field offset: 0x0
	private uint m_FeatureIndex; //Field offset: 0x8

	internal ulong deviceId
	{
		 get { } //Length: 8
	}

	internal uint featureIndex
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(Bone other) { }

	internal ulong get_deviceId() { }

	internal uint get_featureIndex() { }

	public override int GetHashCode() { }

}

