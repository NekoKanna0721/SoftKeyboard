using System;

namespace MyPinyinKeyboard.Controls
{
    public class KeyTappedEventArgs : EventArgs
    {
        // 保持只读属性不变
        public string Key { get; }

        // 设为可写属性，用于在 MainWindow_PreviewKeyDown 中设置
        public char Char { get; set; }

        // 设为可写属性，用于在 MainWindow_PreviewKeyDown 中设置
        public bool IsBackspace { get; set; }
        public bool IsSpace { get; set; }

        // 保持原有的构造函数
        public KeyTappedEventArgs(string key)
        {
            Key = key;

            // 只要是单字符键（包括字母、数字、标点），就将该字符赋给 Char
            if (key.Length == 1)
            {
                Char = key[0];
            }
            else
            {
                // 对于多字符功能键（如 BACKSPACE, SHIFT），Char 设为默认值 \0
                Char = '\0';

                // 根据 Key 自动设置辅助属性 (用于兼容旧逻辑)
                IsBackspace = Key.Equals("BACKSPACE", StringComparison.OrdinalIgnoreCase);
                IsSpace = Key.Equals("SPACE", StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}