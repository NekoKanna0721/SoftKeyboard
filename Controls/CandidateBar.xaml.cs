// Controls/CandidateBar.xaml.cs
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System;

namespace MyPinyinKeyboard.Controls
{
    public partial class CandidateBar : UserControl
    {
        // 确保引用了 Controls 命名空间下的事件参数
        public event EventHandler<CandidateClickedEventArgs> CandidateSelected;

        public CandidateBar()
        {
            InitializeComponent();
        }

        // 用于设置和显示候选词
        public void SetCandidates(List<string> candidates)
        {
            // 确保 CandidatesStackPanel 已经在 CandidateBar.xaml 中定义
            if (CandidatesStackPanel == null) return;

            CandidatesStackPanel.Children.Clear();

            for (int i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                var button = new Button
                {
                    Content = $"{i + 1}. {candidate}",
                    // 【重要】Tag 存储索引 i，以便在点击时直接使用
                    Tag = i,
                    // Name 存储候选词文本
                    Name = $"Candidate_{i}", // Name在这里主要用于调试，Tag更常用
                    Margin = new Thickness(0, 0, 5, 0),
                    Style = (Style)FindResource("CandidateButtonStyle") // 假设样式已定义
                };
                button.Click += CandidateButton_Click;
                CandidatesStackPanel.Children.Add(button);
            }
        }

        private void CandidateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;

            // 1. 从 Content 中获取候选词文本 (需要去除 "1. " 这样的序号前缀)
            // 更简单的做法是从按钮的 Content 中解析出汉字部分
            string fullContent = button?.Content.ToString();
            string selectedCandidate = null;

            if (!string.IsNullOrEmpty(fullContent) && fullContent.Contains("."))
            {
                // 找到第一个句点后的部分作为候选词
                selectedCandidate = fullContent.Substring(fullContent.IndexOf('.') + 1).Trim();
            }

            // 2. 从 Tag 中获取索引 (Tag现在存储的是整数 i)
            if (selectedCandidate != null && button?.Tag is int index)
            {
                // 【核心修正】: 调换参数顺序为 (int index, string candidate)
                // 这解决了 CS1503 错误
                CandidateSelected?.Invoke(this, new CandidateClickedEventArgs(index, selectedCandidate));
            }
        }
    }
}