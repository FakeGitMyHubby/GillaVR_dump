namespace UnityEngine.UIElements;

public struct BackgroundSize : T
{
	private class YProperty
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

		public YProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override Length GetValue(ref BackgroundSize container) { }

		public override void SetValue(ref BackgroundSize container, Length value) { }

	}

	[SerializeField]
	private BackgroundSizeType m_SizeType; //Field offset: 0x0
	[SerializeField]
	private Length m_X; //Field offset: 0x4
	[SerializeField]
	private Length m_Y; //Field offset: 0xC

	public BackgroundSizeType sizeType
	{
		 get { } //Length: 8
		 set { } //Length: 84
	}

	public Length x
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public Length y
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public BackgroundSize(Length sizeX, Length sizeY) { }

	public BackgroundSize(BackgroundSizeType sizeType) { }

	public override bool Equals(object obj) { }

	public bool Equals(BackgroundSize other) { }

	public BackgroundSizeType get_sizeType() { }

	public Length get_x() { }

	public Length get_y() { }

	public override int GetHashCode() { }

	internal static BackgroundSize Initial() { }

	public static bool op_Equality(BackgroundSize style1, BackgroundSize style2) { }

	public static bool op_Inequality(BackgroundSize style1, BackgroundSize style2) { }

	public void set_sizeType(BackgroundSizeType value) { }

	public void set_x(Length value) { }

	public void set_y(Length value) { }

	public override string ToString() { }

}

