namespace UnityEngine.UIElements;

public struct TextAutoSize : TDistance
{
	private class MaxSizeProperty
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

		public MaxSizeProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override Length GetValue(ref TextAutoSize container) { }

		public override void SetValue(ref TextAutoSize container, Length value) { }

	}

	private Length m_MinSize; //Field offset: 0x0
	private Length m_MaxSize; //Field offset: 0x8
	private TextAutoSizeMode m_Mode; //Field offset: 0x10

	public Length maxSize
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Length minSize
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextAutoSizeMode mode
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextAutoSize(TextAutoSizeMode mode, Length minSize, Length maxSize) { }

	public bool Equals(TextAutoSize other) { }

	public override bool Equals(object obj) { }

	[IsReadOnly]
	public Length get_maxSize() { }

	[IsReadOnly]
	public Length get_minSize() { }

	[IsReadOnly]
	public TextAutoSizeMode get_mode() { }

	public override int GetHashCode() { }

	public static TextAutoSize None() { }

	public static bool op_Equality(TextAutoSize left, TextAutoSize right) { }

	public static bool op_Inequality(TextAutoSize left, TextAutoSize right) { }

	public void set_maxSize(Length value) { }

	public void set_minSize(Length value) { }

	public void set_mode(TextAutoSizeMode value) { }

}

