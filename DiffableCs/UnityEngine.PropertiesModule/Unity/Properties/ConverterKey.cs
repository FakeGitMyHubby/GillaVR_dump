namespace Unity.Properties;

internal struct ConverterKey : T
{
	public readonly Type SourceType; //Field offset: 0x0
	public readonly Type DestinationType; //Field offset: 0x8

	public ConverterKey(Type source, Type destination) { }

	public override bool Equals(object obj) { }

	public bool Equals(ConverterKey other) { }

	public override int GetHashCode() { }

	private bool PrintMembers(StringBuilder builder) { }

	public override string ToString() { }

}

