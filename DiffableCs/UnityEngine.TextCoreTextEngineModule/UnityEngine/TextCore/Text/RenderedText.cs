namespace UnityEngine.TextCore.Text;

[IsReadOnly]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule", "UnityEditor.GraphToolsFoundationModule"})]
internal struct RenderedText : T, IEncoderDirect<ImageBufferNative>
{
	protected struct SpecialCharacter
	{
		public Character character; //Field offset: 0x0
		public FontAsset fontAsset; //Field offset: 0x8
		public Material material; //Field offset: 0x10
		public int materialIndex; //Field offset: 0x18

		public SpecialCharacter(Character character, int materialIndex) { }

	}

	public readonly string value; //Field offset: 0x0
	public readonly int valueStart; //Field offset: 0x8
	public readonly int valueLength; //Field offset: 0xC
	public readonly string suffix; //Field offset: 0x10
	public readonly char repeat; //Field offset: 0x18
	public readonly int repeatCount; //Field offset: 0x1C

	public int CharacterCount
	{
		 get { } //Length: 32
	}

	public RenderedText(string value) { }

	public RenderedText(string value, string suffix) { }

	public RenderedText(string value, int start, int length, string suffix = null) { }

	public RenderedText(char repeat, int repeatCount, string suffix = null) { }

	public string CreateString() { }

	public bool Equals(RenderedText other) { }

	public bool Equals(string other) { }

	public override bool Equals(object obj) { }

	public int get_CharacterCount() { }

	public Enumerator GetEnumerator() { }

	public override int GetHashCode() { }

}

