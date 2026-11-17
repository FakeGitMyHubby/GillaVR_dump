namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrFovf
{
	public float AngleLeft; //Field offset: 0x0
	public float AngleRight; //Field offset: 0x4
	public float AngleUp; //Field offset: 0x8
	public float AngleDown; //Field offset: 0xC

	public XrFovf(float angleLeft, float angleRight, float angleUp, float angleDown) { }

}

