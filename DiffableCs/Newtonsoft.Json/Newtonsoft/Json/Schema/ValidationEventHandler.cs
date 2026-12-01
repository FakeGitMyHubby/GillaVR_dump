namespace Newtonsoft.Json.Schema;

public delegate ValidationEventHandler
{

	public ValidationEventHandler(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(object sender, ValidationEventArgs e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(object sender, ValidationEventArgs e) { }

}

