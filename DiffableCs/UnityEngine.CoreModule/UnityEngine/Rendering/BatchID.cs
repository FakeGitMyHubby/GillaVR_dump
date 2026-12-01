namespace UnityEngine.Rendering;

public struct BatchID : KeyValuePair<AudioSpeakerMode, int>
{
	public static readonly BatchID Null; //Field offset: 0x0
	public uint value; //Field offset: 0x0

	private static BatchID() { }

	public override bool Equals(object obj) { }

	public bool Equals(BatchID other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(BatchID a, BatchID b) { }

}

