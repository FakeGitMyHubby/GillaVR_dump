namespace System.Resources;

internal class FileBasedResourceGroveler : IElementReaderWriter<T>
{
	private ResourceManagerMediator _mediator; //Field offset: 0x10

	public FileBasedResourceGroveler(ResourceManagerMediator mediator) { }

	private ResourceSet CreateResourceSet(string file) { }

	private string FindResourceFile(CultureInfo culture, string fileName) { }

	public ResourceSet GrovelForResourceSet(CultureInfo culture, Dictionary<string, ResourceSet> localResourceSets, bool tryParents, bool createIfNotExists, ref StackCrawlMark stackMark) { }

}

