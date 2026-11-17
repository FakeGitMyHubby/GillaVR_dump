namespace Unity.Properties.Internal;

internal class Vector2PropertyBag
{
	private class AProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public AProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override float GetValue(ref Color container) { }

		public override void SetValue(ref Color container, float value) { }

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

		public override float GetValue(ref Vector2 container) { }

		public override void SetValue(ref Vector2 container, float value) { }

	}


	public Vector2PropertyBag() { }

}

