
namespace PCAxis.Paxiom.Parsers
{
    public interface IPXFileParserFactory
    {

        PXFileParser Create();


    }

    public class PXFileParserFactory : IPXFileParserFactory
    {

        public PXFileParserFactory()
        {
        }

        public PXFileParser Create()
        {
            return new PXFileParser();
        }
    }

}