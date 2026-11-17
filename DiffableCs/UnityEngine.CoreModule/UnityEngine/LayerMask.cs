namespace UnityEngine;

[NativeClass("BitField", "struct BitField;")]
[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[NativeHeader("Runtime/BaseClasses/BitField.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct LayerMask
{
	[NativeName("m_Bits")]
	[SerializeField]
	private int m_Mask; //Field offset: 0x0

	public int value
	{
		 get { } //Length: 8
	}

	public int get_value() { }

	public static int GetMask(string[] layerNames) { }

	[NativeMethod("StringToLayer")]
	[StaticAccessor("GetTagManager()", 0)]
	public static int NameToLayer(string layerName) { }

	private static int NameToLayer_Injected(ref ManagedSpanWrapper layerName) { }

	public static int op_Implicit(LayerMask mask) { }

	public static LayerMask op_Implicit(int intVal) { }

}

