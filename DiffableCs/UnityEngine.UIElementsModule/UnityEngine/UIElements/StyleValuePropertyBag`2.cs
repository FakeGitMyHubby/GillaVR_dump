namespace UnityEngine.UIElements;

internal class StyleValuePropertyBag`2
{
	private struct RefCounted
	{
		private int m_RefCount; //Field offset: 0x0
		private uint m_Id; //Field offset: 0x0
		public T value; //Field offset: 0x0

		public int refCount
		{
			 get { } //Length: 8
		}

		public void Acquire() { }

		public static RefCounted<T>* Copy(RefCounted<T>* self) { }

		public static RefCounted<T>* Create(in T value) { }

		public static void Dispose(RefCounted<T>* self) { }

		public int get_refCount() { }

		public static int GetValueHashCode(RefCounted<T>* self) { }

		public void Release() { }

		public static bool ValueEquals(RefCounted<T>* self, RefCounted<T>* other) { }

	}

	private class ValueProperty
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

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

		public ValueProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override TValue GetValue(ref TContainer container) { }

		public override void SetValue(ref TContainer container, TValue value) { }

	}


	public StyleValuePropertyBag`2() { }

}

