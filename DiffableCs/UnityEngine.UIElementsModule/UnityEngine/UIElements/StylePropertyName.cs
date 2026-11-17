namespace UnityEngine.UIElements;

public struct StylePropertyName : T, T2
{
	private class NameProperty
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

		public NameProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override string GetValue(ref StylePropertyName container) { }

		public override void SetValue(ref StylePropertyName container, string value) { }

	}

	[CompilerGenerated]
	private readonly StylePropertyId <id>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <name>k__BackingField; //Field offset: 0x8

	internal StylePropertyId id
	{
		[CompilerGenerated]
		[IsReadOnly]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 8
	}

	private string name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StylePropertyName(StylePropertyId stylePropertyId) { }

	public StylePropertyName(string name) { }

	public override bool Equals(object other) { }

	public bool Equals(StylePropertyName other) { }

	[CompilerGenerated]
	[IsReadOnly]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal StylePropertyId get_id() { }

	[CompilerGenerated]
	[IsReadOnly]
	private string get_name() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StylePropertyName lhs, StylePropertyName rhs) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal static StylePropertyId StylePropertyIdFromString(string name) { }

	private bool System.IEquatable<UnityEngine.UIElements.StyleSheets.StylePropertyId>.Equals(StylePropertyId other) { }

	public override string ToString() { }

}

