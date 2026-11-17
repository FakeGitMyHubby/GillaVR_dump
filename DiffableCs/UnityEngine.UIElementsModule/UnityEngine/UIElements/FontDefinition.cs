namespace UnityEngine.UIElements;

public struct FontDefinition : T
{
	private class FontAssetProperty
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

		public override bool IsReadOnly
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public FontAssetProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override FontAsset GetValue(ref FontDefinition container) { }

		public override void SetValue(ref FontDefinition container, FontAsset value) { }

	}

	[SerializeField]
	private Font m_Font; //Field offset: 0x0
	[SerializeField]
	private FontAsset m_FontAsset; //Field offset: 0x8

	public Font font
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public FontAsset fontAsset
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public bool Equals(FontDefinition other) { }

	public override bool Equals(object obj) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static FontDefinition From(in EntityId entityId) { }

	public static FontDefinition FromFont(Font f) { }

	internal static FontDefinition FromObject(object obj) { }

	public static FontDefinition FromSDFFont(FontAsset f) { }

	[IsReadOnly]
	public Font get_font() { }

	[IsReadOnly]
	public FontAsset get_fontAsset() { }

	public override int GetHashCode() { }

	[IsReadOnly]
	internal Object GetSelectedFont() { }

	public void set_font(Font value) { }

	public void set_fontAsset(FontAsset value) { }

	internal static void To(in FontDefinition fontDefinition, out EntityId entityId) { }

	public override string ToString() { }

}

