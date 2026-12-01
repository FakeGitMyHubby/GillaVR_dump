namespace Mono.Globalization.Unicode;

internal class ContractionComparer : Func<byte[], NetAddress, bool>
{
	public static readonly ContractionComparer Instance; //Field offset: 0x0

	private static ContractionComparer() { }

	public ContractionComparer() { }

	public int Compare(Contraction c1, Contraction c2) { }

}

