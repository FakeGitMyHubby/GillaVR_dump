//Type is in global namespace

[Preserve]
public class PagingJSON
{
	public string next; //Field offset: 0x10
	public string previous; //Field offset: 0x18
	public CursorsJson cursors; //Field offset: 0x20

	public PagingJSON() { }

}

