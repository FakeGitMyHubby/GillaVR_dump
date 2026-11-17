namespace System.ComponentModel;

public class LicFileLicenseProvider : LicenseProvider
{
	private class ArraySubsetEnumerator : T
	{
		private readonly Array _array; //Field offset: 0x10
		private readonly int _total; //Field offset: 0x18
		private int _current; //Field offset: 0x1C

		public object Current
		{
			 get { } //Length: 92
		}

		public ArraySubsetEnumerator(Array array, int count) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}


	public LicFileLicenseProvider() { }

	protected virtual string GetKey(Type type) { }

	public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions) { }

	protected virtual bool IsKeyValid(string key, Type type) { }

}

