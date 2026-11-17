namespace Photon.Voice;

public interface ObjectFactory`2 : T
{

	public bool Free(TType obj) { }

	public bool Free(TType obj, TInfo info) { }

	public TType New() { }

	public TType New(TInfo info) { }

}

