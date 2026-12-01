namespace UnityEngine.UIElements;

public struct FontDefinition : T
{
	private class FontAssetProperty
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

		public FontAssetProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override FontAsset GetValue(ref FontDefinition container) { }

		public override void SetValue(ref FontDefinition container, FontAsset value) { }

	}

	private Font m_Font; //Field offset: 0x0
	private FontAsset m_FontAsset; //Field offset: 0x8

	public Font font
	{
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public FontAsset fontAsset
	{
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public bool Equals(FontDefinition other) { }

	public override bool Equals(object obj) { }

	internal static FontDefinition From(in EntityId entityId) { }

	public static FontDefinition FromFont(Font f) { }

	internal static FontDefinition FromObject(object obj) { }

	public static FontDefinition FromSDFFont(FontAsset f) { }

	public Font get_font() { }

	public FontAsset get_fontAsset() { }

	public override int GetHashCode() { }

	internal Object GetSelectedFont() { }

	public void set_font(Font value) { }

	public void set_fontAsset(FontAsset value) { }

	internal static void To(in FontDefinition fontDefinition, out EntityId entityId) { }

	public override string ToString() { }

}

