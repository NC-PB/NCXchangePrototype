using ConverterPrototype.Model;
using System;

namespace ConverterPrototype.Parser
{
    public interface IParser
    {
        string[] Parse(String[] content);

        NcProgram ParseToNcProgram(string[] content);
    }
}
