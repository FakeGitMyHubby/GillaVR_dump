namespace Fusion;

[AttributeUsage(8, Inherited = False, AllowMultiple = False)]
public sealed class NetworkInputWeavedAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <WordCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly uint <Key>k__BackingField; //Field offset: 0x14

	public uint Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int WordCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkInputWeavedAttribute(uint key, int wordCount) { }

	[CompilerGenerated]
	public uint get_Key() { }

	[CompilerGenerated]
	public int get_WordCount() { }

}

