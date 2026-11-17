namespace System.Net;

[DefaultMember("Item")]
internal sealed class TrackingValidationObjectDictionary : StringDictionary
{
	private sealed class ReadStateInfo
	{
		[CompilerGenerated]
		private byte <Val>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private byte <Pos>k__BackingField; //Field offset: 0x11

		internal byte Pos
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal byte Val
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public ReadStateInfo() { }

		[CompilerGenerated]
		internal byte get_Pos() { }

		[CompilerGenerated]
		internal byte get_Val() { }

		[CompilerGenerated]
		internal void set_Pos(byte value) { }

		[CompilerGenerated]
		internal void set_Val(byte value) { }

	}

	private readonly Dictionary<string, ValidateAndParseValue> _validators; //Field offset: 0x18
	private Dictionary<string, object> _internalObjects; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsChanged>k__BackingField; //Field offset: 0x28

	internal bool IsChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string Item
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal TrackingValidationObjectDictionary(Dictionary<string, ValidateAndParseValue> validators) { }

	public override void Add(string key, string value) { }

	public override void Clear() { }

	[CompilerGenerated]
	internal bool get_IsChanged() { }

	public override string get_Item(string key) { }

	internal object InternalGet(string key) { }

	internal void InternalSet(string key, object value) { }

	private void PersistValue(string key, string value, bool addValue) { }

	public override void Remove(string key) { }

	[CompilerGenerated]
	internal void set_IsChanged(bool value) { }

	public override void set_Item(string key, string value) { }

}

