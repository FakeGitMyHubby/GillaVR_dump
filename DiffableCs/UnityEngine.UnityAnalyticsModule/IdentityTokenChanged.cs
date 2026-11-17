//Type is in global namespace

public delegate IdentityTokenChanged
{

	public IdentityTokenChanged(object object, nint method) { }

	public virtual void Invoke(string token) { }

}

