namespace SCSIMS2.Web.Services.Contracts;

public interface IHTMLParserService
{
    MarkupString MarkupParser(string value);
}
