// Logic/KeyboardHook.cs
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace MyPinyinKeyboard.Logic
{
    // 定义一个委托，用于将按键事件安全地传回给 MainWindow 的 UI 线程
    // 返回值 bool 决定是否拦截（true: 拦截，不传给下一个程序）
    public delegate bool KeyEventHandler(Key key, char charToProcess, int vkCode, bool isDown);

    public static class KeyboardHook
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);

        // 钩子回调委托
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private static LowLevelKeyboardProc _hookProc; // 必须是静态字段，防止被垃圾回收

        private static IntPtr _hookID = IntPtr.Zero;

        // 注意：KeyIntercepted 现在返回 bool，用于通知钩子是否拦截按键
        public static event KeyEventHandler KeyIntercepted;

        public static void Start()
        {
            // ... (启动逻辑不变)
            if (_hookID == IntPtr.Zero)
            {
                _hookProc = HookCallback;
                using (Process curProcess = Process.GetCurrentProcess())
                using (ProcessModule curModule = curProcess.MainModule)
                {
                    _hookID = SetWindowsHookEx(WH_KEYBOARD_LL, _hookProc, GetModuleHandle(curModule.ModuleName), 0);
                    if (_hookID == IntPtr.Zero)
                    {
                        Debug.WriteLine($"[Hook] Failed to set hook: {Marshal.GetLastWin32Error()}");
                    }
                    else
                    {
                        Debug.WriteLine("[Hook] Global keyboard hook installed successfully.");
                    }
                }
            }
        }

        public static void Stop()
        {
            // ... (停止逻辑不变)
            if (_hookID != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hookID);
                _hookID = IntPtr.Zero;
                Debug.WriteLine("[Hook] Global keyboard hook uninstalled.");
            }
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            // 这是底层钩子回调函数，它在系统线程中执行
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Key key = KeyInterop.KeyFromVirtualKey(vkCode);

                bool isDown = (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN);

                // 仅在按键按下时，我们才触发事件并考虑拦截
                if (isDown)
                {
                    char charToProcess = GetCharFromKey(vkCode);

                    // 触发事件到 MainWindow。注意：这是跨线程调用，Dispatcher.Invoke是必须的。
                    // KeyIntercepted 返回值 (isHandled) 决定了是否拦截
                    if (KeyIntercepted != null)
                    {
                        // 由于 KeyIntercepted 必须在 UI 线程上执行，它不能阻塞 Hook 线程，
                        // 但它必须返回一个同步结果。
                        // 在实际 WPF/Hook 混合编程中，这是一个难点。我们只能假定 Dispatcher.Invoke 足够快。
                        // MainWindow 的 OnKeyIntercepted 必须返回处理结果。
                        bool isHandled = KeyIntercepted.Invoke(key, charToProcess, vkCode, isDown);

                        // 【关键修复点】：如果 MainWindow 成功处理（isHandled为true），则返回 (IntPtr)1 拦截按键。
                        if (isHandled)
                        {
                            return (IntPtr)1; // 拦截按键，阻止系统自带输入法或应用程序接收此键
                        }
                    }
                }
            }

            // 如果我们没有处理或没有拦截，则将按键传递给下一个钩子（系统继续处理）
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        private static char GetCharFromKey(int vkCode)
        {
            // ... (GetCharFromKey 逻辑不变)
            if (vkCode >= 0x41 && vkCode <= 0x5A) // A-Z 键
            {
                bool isShift = (GetKeyState(0x10) & 0x8000) != 0; // VK_SHIFT
                bool isCaps = (GetKeyState(0x14) & 0x0001) != 0; // VK_CAPITAL

                if (isCaps ^ isShift)
                    return (char)vkCode; // 大写
                else
                    return char.ToLower((char)vkCode); // 小写
            }

            return '\0';
        }
    }
}