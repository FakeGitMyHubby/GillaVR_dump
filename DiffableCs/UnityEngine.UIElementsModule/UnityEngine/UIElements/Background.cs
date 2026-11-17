namespace UnityEngine.UIElements;

public struct Background : T2
{
	private class VectorImageProperty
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

		public VectorImageProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override VectorImage GetValue(ref Background container) { }

		public override void SetValue(ref Background container, VectorImage value) { }

	}

	[SerializeField]
	private Texture2D m_Texture; //Field offset: 0x0
	[SerializeField]
	private Sprite m_Sprite; //Field offset: 0x8
	[SerializeField]
	private RenderTexture m_RenderTexture; //Field offset: 0x10
	[SerializeField]
	private VectorImage m_VectorImage; //Field offset: 0x18

	public RenderTexture renderTexture
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public Sprite sprite
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public Texture2D texture
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	public VectorImage vectorImage
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public override bool Equals(object obj) { }

	public bool Equals(Background other) { }

	internal static Background From(in EntityId entityId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static Background FromObject(object obj) { }

	public static Background FromRenderTexture(RenderTexture rt) { }

	public static Background FromSprite(Sprite s) { }

	public static Background FromTexture2D(Texture2D t) { }

	public static Background FromVectorImage(VectorImage vi) { }

	public RenderTexture get_renderTexture() { }

	public Sprite get_sprite() { }

	public Texture2D get_texture() { }

	public VectorImage get_vectorImage() { }

	public override int GetHashCode() { }

	public Object GetSelectedImage() { }

	public static bool op_Equality(Background lhs, Background rhs) { }

	public void set_renderTexture(RenderTexture value) { }

	public void set_sprite(Sprite value) { }

	public void set_texture(Texture2D value) { }

	public void set_vectorImage(VectorImage value) { }

	internal static void To(in Background background, out EntityId entityId) { }

	public override string ToString() { }

}

