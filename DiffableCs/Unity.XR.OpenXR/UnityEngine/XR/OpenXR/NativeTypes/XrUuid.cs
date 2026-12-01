namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrUuid : List<string>
{
	private readonly ulong <dataPart1>k__BackingField; //Field offset: 0x0
	private readonly ulong <dataPart2>k__BackingField; //Field offset: 0x8

	public ulong dataPart1
	{
		 get { } //Length: 8
	}

	public ulong dataPart2
	{
		 get { } //Length: 8
	}

	public static XrUuid empty
	{
		 get { } //Length: 12
	}

	public XrUuid(ulong dataPart1, ulong dataPart2) { }

	public bool Equals(XrUuid other) { }

	public ulong get_dataPart1() { }

	public ulong get_dataPart2() { }

	public static XrUuid get_empty() { }

	public override string ToString() { }

}

