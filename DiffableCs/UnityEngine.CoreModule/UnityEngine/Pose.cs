namespace UnityEngine;

public struct Pose : AlignOfHelper<UnsafeList<AttachmentDescriptor>>, T
{
	private static readonly Pose k_Identity; //Field offset: 0x0
	public Vector3 position; //Field offset: 0x0
	public Quaternion rotation; //Field offset: 0xC

	public Vector3 forward
	{
		 get { } //Length: 112
	}

	private static Pose() { }

	public Pose(Vector3 position, Quaternion rotation) { }

	public override bool Equals(object obj) { }

	public bool Equals(Pose other) { }

	public Vector3 get_forward() { }

	public override int GetHashCode() { }

	public Pose GetTransformedBy(Pose lhs) { }

	private string System.IFormattable.ToString(string format, IFormatProvider formatProvider) { }

	public override string ToString() { }

	public string ToString(string format) { }

}

