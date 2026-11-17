namespace Unity.Properties;

[IsReadOnly]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct ConverterKey : IEquatable<T>
{
	public readonly Type SourceType; //Field offset: 0x0
	public readonly Type DestinationType; //Field offset: 0x8

	public ConverterKey(Type source, Type destination) { }

	[CompilerGenerated]
	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public bool Equals(ConverterKey other) { }

	[CompilerGenerated]
	public override int GetHashCode() { }

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public override string ToString() { }

}

