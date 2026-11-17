namespace Unity.Properties.Internal;

internal class SystemVersionPropertyBag
{
	private class BuildProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public BuildProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Version container) { }

		public override void SetValue(ref Version container, int value) { }

	}

	private class MajorProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public MajorProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Version container) { }

		public override void SetValue(ref Version container, int value) { }

	}

	private class MinorProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public MinorProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override int GetValue(ref Version container) { }

		public override void SetValue(ref Version container, int value) { }

	}

	private class SizeProperty
	{

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 64
		}

		public SizeProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override Vector3Int GetValue(ref BoundsInt container) { }

		public override void SetValue(ref BoundsInt container, Vector3Int value) { }

	}


	public SystemVersionPropertyBag() { }

}

