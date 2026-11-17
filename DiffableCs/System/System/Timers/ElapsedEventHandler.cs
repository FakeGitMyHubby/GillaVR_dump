namespace System.Timers;

public delegate ElapsedEventHandler
{

	public ElapsedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, ElapsedEventArgs e) { }

}

