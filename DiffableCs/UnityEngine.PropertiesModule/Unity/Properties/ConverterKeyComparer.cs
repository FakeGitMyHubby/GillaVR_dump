namespace Unity.Properties;

internal sealed class ConverterKeyComparer : PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest>
{
	public static readonly ConverterKeyComparer Instance; //Field offset: 0x0

	private static ConverterKeyComparer() { }

	public ConverterKeyComparer() { }

	public bool Equals(ConverterKey x, ConverterKey y) { }

	public int GetHashCode(ConverterKey obj) { }

}

