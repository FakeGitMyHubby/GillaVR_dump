namespace UnityEngine.UIElements;

public struct Cursor : T
{
	private class DefaultCursorIdProperty
	{
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 8
		}

		public DefaultCursorIdProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Cursor container) { }

		public override void SetValue(ref Cursor container, int value) { }

	}

	private EntityId m_Texture; //Field offset: 0x0
	private int m_DefaultCursorId; //Field offset: 0x8
	private int __dummy; //Field offset: 0xC
	private Vector2 m_Hotspot; //Field offset: 0x10

	internal int defaultCursorId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 hotspot
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Texture2D texture
	{
		 get { } //Length: 100
		 set { } //Length: 148
	}

	public override bool Equals(object obj) { }

	public bool Equals(Cursor other) { }

	internal int get_defaultCursorId() { }

	public Vector2 get_hotspot() { }

	public Texture2D get_texture() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Cursor style1, Cursor style2) { }

	internal void set_defaultCursorId(int value) { }

	public void set_hotspot(Vector2 value) { }

	public void set_texture(Texture2D value) { }

	public override string ToString() { }

}

