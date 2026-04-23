using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Your_AI
{
    public class Bug
    {
        public string Error;
        public int Line;
        public string Document;

        public Bug()
        {

        }

        public Bug(string _Error, int _Line, string _Document)
        {
            Error = _Error;
            Line = _Line;
            Document = _Document;
        }
    }
}