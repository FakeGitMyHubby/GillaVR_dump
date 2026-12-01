namespace UnityEngine.UIElements;

public struct TextShadow : T
{
	private class ColorProperty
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

		public ColorProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Color GetValue(ref TextShadow container) { }

		public override void SetValue(ref TextShadow container, Color value) { }

	}

	public Color color; //Field offset: 0x0
	public Vector2 offset; //Field offset: 0x10
	public float blurRadius; //Field offset: 0x18

	public override bool Equals(object obj) { }

	public bool Equals(TextShadow other) { }

	public override int GetHashCode() { }

	internal static TextShadow LerpUnclamped(TextShadow a, TextShadow b, float t) { }

	public static bool op_Equality(TextShadow style1, TextShadow style2) { }

	public static bool op_Inequality(TextShadow style1, TextShadow style2) { }

	public override string ToString() { }

}

