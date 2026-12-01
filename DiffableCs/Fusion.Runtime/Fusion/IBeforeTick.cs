namespace Fusion;

public interface IBeforeTick : IPropertyAccept<Cursor>
{

	public void BeforeTick() { }

}

