namespace System.Net;

internal sealed class TrackingValidationObjectDictionary : StringDictionary
{
	private sealed class ReadStateInfo
	{
		private byte <Val>k__BackingField; //Field offset: 0x10
		private byte <Pos>k__BackingField; //Field offset: 0x11

		internal byte Pos
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal byte Val
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ReadStateInfo() { }

		internal byte get_Pos() { }

		internal byte get_Val() { }

		internal void set_Pos(byte value) { }

		internal void set_Val(byte value) { }

	}

	private readonly Dictionary<string, ValidateAndParseValue> _validators; //Field offset: 0x18
	private Dictionary<string, object> _internalObjects; //Field offset: 0x20
	private bool <IsChanged>k__BackingField; //Field offset: 0x28

	internal bool IsChanged
	{
		 get { } //Length: 8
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

	internal bool get_IsChanged() { }

	public override string get_Item(string key) { }

	internal object InternalGet(string key) { }

	internal void InternalSet(string key, object value) { }

	private void PersistValue(string key, string value, bool addValue) { }

	public override void Remove(string key) { }

	internal void set_IsChanged(bool value) { }

	public override void set_Item(string key, string value) { }

}

