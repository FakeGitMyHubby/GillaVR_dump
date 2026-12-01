namespace UnityEngine.UIElements;

public struct StylePropertyName : T, IEnumerator<TResult>
{
	private class NameProperty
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

		public NameProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override string GetValue(ref StylePropertyName container) { }

		public override void SetValue(ref StylePropertyName container, string value) { }

	}

	private readonly StylePropertyId <id>k__BackingField; //Field offset: 0x0
	private readonly string <name>k__BackingField; //Field offset: 0x8

	internal StylePropertyId id
	{
		 get { } //Length: 8
	}

	private string name
	{
		 get { } //Length: 8
	}

	internal StylePropertyName(StylePropertyId stylePropertyId) { }

	public StylePropertyName(string name) { }

	public override bool Equals(object other) { }

	public bool Equals(StylePropertyName other) { }

	internal StylePropertyId get_id() { }

	private string get_name() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StylePropertyName lhs, StylePropertyName rhs) { }

	internal static StylePropertyId StylePropertyIdFromString(string name) { }

	private bool System.IEquatable<UnityEngine.UIElements.StyleSheets.StylePropertyId>.Equals(StylePropertyId other) { }

	public override string ToString() { }

}

