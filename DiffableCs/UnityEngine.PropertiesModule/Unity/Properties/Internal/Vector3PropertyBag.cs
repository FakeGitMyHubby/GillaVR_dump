namespace Unity.Properties.Internal;

internal class Vector3PropertyBag
{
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

		public override float GetValue(ref Vector3 container) { }

		public override void SetValue(ref Vector3 container, float value) { }

	}

	private class YProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public YProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override float GetValue(ref Vector2 container) { }

		public override void SetValue(ref Vector2 container, float value) { }

	}

	private class YProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public YProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override float GetValue(ref Vector3 container) { }

		public override void SetValue(ref Vector3 container, float value) { }

	}


	public Vector3PropertyBag() { }

}

