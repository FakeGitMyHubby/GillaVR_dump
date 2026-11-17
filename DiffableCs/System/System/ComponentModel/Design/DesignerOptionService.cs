namespace System.ComponentModel.Design;

public abstract class DesignerOptionService
{
	[DefaultMember("Item")]
	[Editor(null, "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[TypeConverter(typeof(DesignerOptionConverter))]
	public sealed class DesignerOptionCollection : T3
	{
		private sealed class EqualityWeakReference : WeakReference
		{
			private int _hashCode; //Field offset: 0x20

			internal EqualityWeakReference(object o) { }

			public override bool Equals(object o) { }

			public override int GetHashCode() { }

		}

		private DesignerOptionService _service; //Field offset: 0x10
		private string _name; //Field offset: 0x18
		private object _value; //Field offset: 0x20
		private ArrayList _children; //Field offset: 0x28
		private PropertyDescriptorCollection _properties; //Field offset: 0x30

		public int Count
		{
			 get { } //Length: 44
		}

		public string Name
		{
			 get { } //Length: 8
		}

		public PropertyDescriptorCollection Properties
		{
			 get { } //Length: 1840
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 4
		}

		public void CopyTo(Array array, int index) { }

		private void EnsurePopulated() { }

		public int get_Count() { }

		public string get_Name() { }

		public PropertyDescriptorCollection get_Properties() { }

		public IEnumerator GetEnumerator() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

	}

	private class OptionPropertyDescriptor : PropertyDescriptor
	{
		private DesignerOptionCollection _option; //Field offset: 0x88

		public override Type ComponentType
		{
			 get { } //Length: 20
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override Type PropertyType
		{
			 get { } //Length: 20
		}

		internal OptionPropertyDescriptor(DesignerOptionCollection option) { }

		public override bool CanResetValue(object component) { }

		public override Type get_ComponentType() { }

		public override bool get_IsReadOnly() { }

		public override Type get_PropertyType() { }

		public override object GetValue(object component) { }

		public override void ResetValue(object component) { }

		public override void SetValue(object component, object value) { }

		public override bool ShouldSerializeValue(object component) { }

	}


	protected virtual void PopulateOptionCollection(DesignerOptionCollection options) { }

}

