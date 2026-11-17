namespace System;

public class UriBuilder
{
	private bool _changed; //Field offset: 0x10
	private string _fragment; //Field offset: 0x18
	private string _host; //Field offset: 0x20
	private string _password; //Field offset: 0x28
	private string _path; //Field offset: 0x30
	private int _port; //Field offset: 0x38
	private string _query; //Field offset: 0x40
	private string _scheme; //Field offset: 0x48
	private string _schemeDelimiter; //Field offset: 0x50
	private Uri _uri; //Field offset: 0x58
	private string _username; //Field offset: 0x60

	public string Host
	{
		 get { } //Length: 8
	}

	public string Path
	{
		 set { } //Length: 192
	}

	public int Port
	{
		 set { } //Length: 104
	}

	public string Query
	{
		 set { } //Length: 184
	}

	public Uri Uri
	{
		 get { } //Length: 160
	}

	public UriBuilder(string uri) { }

	public UriBuilder(Uri uri) { }

	public override bool Equals(object rparam) { }

	public string get_Host() { }

	public Uri get_Uri() { }

	public override int GetHashCode() { }

	private void Init(Uri uri) { }

	public void set_Path(string value) { }

	public void set_Port(int value) { }

	public void set_Query(string value) { }

	private void SetFieldsFromUri(Uri uri) { }

	public override string ToString() { }

}

