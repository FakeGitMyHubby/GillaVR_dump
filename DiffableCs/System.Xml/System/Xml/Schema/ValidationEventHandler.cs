namespace System.Xml.Schema;

public delegate ValidationEventHandler
{

	public ValidationEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, ValidationEventArgs e) { }

}

