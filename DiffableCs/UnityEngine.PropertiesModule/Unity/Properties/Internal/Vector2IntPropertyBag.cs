namespace Unity.Properties.Internal;

internal class Vector2IntPropertyBag
{
	private class WProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public WProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override float GetValue(ref Vector4 container) { }

		public override void SetValue(ref Vector4 container, float value) { }

	}

	private class XProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public XProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Vector2Int container) { }

		public override void SetValue(ref Vector2Int container, int value) { }

	}


	public Vector2IntPropertyBag() { }

}

