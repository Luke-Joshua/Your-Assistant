using System;

namespace Your_AI.Csv_Databases
{
    public class CsvErrors
    {
        string Message;
        string Stack;
        int Indexer;
        public CsvErrors(string _Message, string _Stack, int _Indexer)
        {
            Message = _Message;
            Stack = _Stack;
            Indexer = _Indexer;
        }
    }
}