namespace System;

internal sealed class OrdinalCaseSensitiveComparer : OrdinalComparer, HashSet<string>
{

	public OrdinalCaseSensitiveComparer() { }

	public override int Compare(string x, string y) { }

	public override bool Equals(string x, string y) { }

	public override int GetHashCode(string obj) { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

