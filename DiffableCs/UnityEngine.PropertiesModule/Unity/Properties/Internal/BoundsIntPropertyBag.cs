namespace Unity.Properties.Internal;

internal class BoundsIntPropertyBag
{
	private class ExtentsProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public ExtentsProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3 GetValue(ref Bounds container) { }

		public override void SetValue(ref Bounds container, Vector3 value) { }

	}

	private class PositionProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public PositionProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3Int GetValue(ref BoundsInt container) { }

		public override void SetValue(ref BoundsInt container, Vector3Int value) { }

	}


	public BoundsIntPropertyBag() { }

}

