namespace Fusion;

[AttributeUsage(8, Inherited = False, AllowMultiple = False)]
[Conditional("FUSION_ANALYZER")]
public sealed class StructExplicitAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <Size>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <Pack>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <AllowOversizing>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <EmitWordOffsets>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <WordCountName>k__BackingField; //Field offset: 0x20

	public bool AllowOversizing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool EmitWordOffsets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int Pack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int Size
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string WordCountName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StructExplicitAttribute(int Size) { }

	[CompilerGenerated]
	public bool get_AllowOversizing() { }

	[CompilerGenerated]
	public bool get_EmitWordOffsets() { }

	[CompilerGenerated]
	public int get_Pack() { }

	[CompilerGenerated]
	public int get_Size() { }

	[CompilerGenerated]
	public string get_WordCountName() { }

	[CompilerGenerated]
	public void set_AllowOversizing(bool value) { }

	[CompilerGenerated]
	public void set_EmitWordOffsets(bool value) { }

	[CompilerGenerated]
	public void set_Pack(int value) { }

	[CompilerGenerated]
	public void set_WordCountName(string value) { }

}

