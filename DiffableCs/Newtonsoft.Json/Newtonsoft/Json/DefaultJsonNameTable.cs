namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
public class DefaultJsonNameTable : JsonNameTable
{
	private static readonly int HashCodeRandomizer; //Field offset: 0x0
	private int _count; //Field offset: 0x10
	private Entry[] _entries; //Field offset: 0x18
	private int _mask; //Field offset: 0x20

	private static DefaultJsonNameTable() { }

	public DefaultJsonNameTable() { }

	public string Add(string key) { }

	private string AddEntry(string str, int hashCode) { }

	public override string Get(char[] key, int start, int length) { }

	private void Grow() { }

	private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length) { }

}

