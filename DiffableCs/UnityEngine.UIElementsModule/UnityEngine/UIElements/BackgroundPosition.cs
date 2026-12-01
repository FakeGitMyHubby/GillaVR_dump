namespace UnityEngine.UIElements;

public struct BackgroundPosition : T
{
	private class OffsetProperty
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

		public OffsetProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Length GetValue(ref BackgroundPosition container) { }

		public override void SetValue(ref BackgroundPosition container, Length value) { }

	}

	public BackgroundPositionKeyword keyword; //Field offset: 0x0
	public Length offset; //Field offset: 0x4

	public BackgroundPosition(BackgroundPositionKeyword keyword) { }

	public BackgroundPosition(BackgroundPositionKeyword keyword, Length offset) { }

	public override bool Equals(object obj) { }

	public bool Equals(BackgroundPosition other) { }

	public override int GetHashCode() { }

	internal static BackgroundPosition Initial() { }

	public static bool op_Equality(BackgroundPosition style1, BackgroundPosition style2) { }

	public static bool op_Inequality(BackgroundPosition style1, BackgroundPosition style2) { }

	public override string ToString() { }

}

