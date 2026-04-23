using System.Threading;

namespace Your_AI
{
    public class CalledCommand
    {
        public string Post_CommandID = "";
        public string AudioInput = "";
        public double AudioConfidence = 0.1;
        public bool Post_Successed = false;
        public bool Post_Understood = false;
        public bool Post_CommandCalled = false;
        public bool Called = false;
        public Thread Thrd;

        public CalledCommand(string audio, double Confidence)
        {
            AudioInput = audio;
            AudioConfidence = Confidence;
        }
    }
}
