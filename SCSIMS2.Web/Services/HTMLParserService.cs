namespace SCSIMS2.Web.Services;

public class HTMLParserService : IHTMLParserService
{
    public MarkupString MarkupParser(string value)
    {
        return (MarkupString)value;
    }
}
