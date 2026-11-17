namespace UnityEngine.UIElements;

internal struct Hashes
{
	internal class PropertyBag
	{
		private class IdProperty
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

			public IdProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override StylePropertyId GetValue(ref StylePropertyName container) { }

			public override void SetValue(ref StylePropertyName container, StylePropertyId value) { }

		}

		private class ValuesMaterialDefinition
		{
			[CompilerGenerated]
			private static class <>O
			{
				public static Func<List<FilterFunction>, List<FilterFunction>, bool> <0>__IsSame; //Field offset: 0x0

			}

			[CompilerGenerated]
			private readonly Func<MaterialDefinition, MaterialDefinition, bool> <SameFunc>k__BackingField; //Field offset: 0x88

			public override Func<MaterialDefinition, MaterialDefinition, bool> SameFunc
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public ValuesMaterialDefinition() { }

			protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref MaterialDefinition a, ref MaterialDefinition b) { }

			protected override MaterialDefinition Copy(MaterialDefinition value) { }

			[CompilerGenerated]
			public override Func<MaterialDefinition, MaterialDefinition, bool> get_SameFunc() { }

			private static MaterialPropertyValue GetValueOrDefault(List<MaterialPropertyValue> srcList, List<MaterialPropertyValue> refList, int index) { }

			private static bool IsSame(MaterialDefinition a, MaterialDefinition b) { }

			private static void Lerp(MaterialDefinition a, MaterialDefinition b, ref MaterialDefinition result, float t) { }

			private static MaterialPropertyValue LerpPropertyValues(MaterialPropertyValue a, MaterialPropertyValue b, float t) { }

			protected sealed override void UpdateComputedStyle() { }

			protected sealed override void UpdateComputedStyle(int i) { }

			protected sealed override void UpdateValues() { }

		}


		public PropertyBag() { }

	}

	[FixedBuffer(typeof(int), 4)]
	public <hashes>e__FixedBuffer hashes; //Field offset: 0x0

}

