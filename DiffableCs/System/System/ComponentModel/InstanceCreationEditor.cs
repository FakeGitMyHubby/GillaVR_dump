namespace System.ComponentModel;

public abstract class InstanceCreationEditor
{

	public virtual string Text
	{
		 get { } //Length: 64
	}

	protected InstanceCreationEditor() { }

	public abstract object CreateInstance(ITypeDescriptorContext context, Type instanceType) { }

	public virtual string get_Text() { }

}

