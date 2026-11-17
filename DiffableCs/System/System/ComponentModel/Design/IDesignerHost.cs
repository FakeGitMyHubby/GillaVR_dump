namespace System.ComponentModel.Design;

public interface IDesignerHost : T
{

	public IComponent RootComponent
	{
		 get { } //Length: 0
	}

	public IComponent get_RootComponent() { }

	public IDesigner GetDesigner(IComponent component) { }

}

