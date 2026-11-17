namespace Unity.Properties.Internal;

internal class BoundsPropertyBag
{
	private class CenterProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public CenterProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3 GetValue(ref Bounds container) { }

		public override void SetValue(ref Bounds container, Vector3 value) { }

	}

	private class HeightProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public HeightProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref RectInt container) { }

		public override void SetValue(ref RectInt container, int value) { }

	}


	public BoundsPropertyBag() { }

}

