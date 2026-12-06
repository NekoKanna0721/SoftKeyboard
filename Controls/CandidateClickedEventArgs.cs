// Controls/CandidateClickedEventArgs.cs

using System;

namespace MyPinyinKeyboard.Controls
{
    // 注意：您在 MainWindow.xaml.cs 中使用的命名是 CandidateClickedEventArgs
    public class CandidateClickedEventArgs : EventArgs
    {
        public int Index { get; }
        public string Candidate { get; }

        public CandidateClickedEventArgs(int index, string candidate)
        {
            Index = index;
            Candidate = candidate;
        }
    }
}