namespace System;

public sealed class CultureAwareComparer : StringComparer, T
{
	private readonly CompareInfo _compareInfo; //Field offset: 0x10
	private CompareOptions _options; //Field offset: 0x18

	internal CultureAwareComparer(CultureInfo culture, CompareOptions options) { }

	internal CultureAwareComparer(CompareInfo compareInfo, CompareOptions options) { }

	private CultureAwareComparer(SerializationInfo info, StreamingContext context) { }

	public override int Compare(string x, string y) { }

	public override bool Equals(string x, string y) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode(string obj) { }

	public override int GetHashCode() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

