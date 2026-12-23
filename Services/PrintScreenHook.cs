using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace OctoCapture.Services
{
    /// <summary>
    /// PrtSc 키를 가로채 지정한 동작을 실행한다 (Windows 캡처 도구보다 먼저 처리).
    /// Windows 11은 PrtSc를 캡처 도구에 연결해 두어 RegisterHotKey로는 대체되지 않을 수 있으므로
    /// 저수준 키보드 훅을 쓴다. 시스템 설정은 바꾸지 않으며, 해제하거나 앱을 종료하면 원래 동작으로 돌아간다.
    /// Alt/Ctrl/Shift/Win과 함께 누른 PrtSc는 그대로 Windows에 넘긴다.
    /// </summary>
    public sealed class PrintScreenHook : IDisposable
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100, WM_KEYUP = 0x0101, WM_SYSKEYDOWN = 0x0104, WM_SYSKEYUP = 0x0105;
        private const int VK_SNAPSHOT = 0x2C;
        private static readonly int[] ModifierKeys = { 0x10, 0x11, 0x12, 0x5B, 0x5C }; // Shift, Ctrl, Alt, LWin, RWin

        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandle(string? lpModuleName);

        private readonly Action _action;
        private readonly Dispatcher _ui;
        private readonly HookProc _proc; // 훅이 살아 있는 동안 GC되지 않도록 참조 유지
        private Dispatcher? _hookThread;
        private IntPtr _hook;
        private bool _swallowing; // 키다운을 가로챈 상태 (자동 반복 무시, 키업도 함께 가로챔)

        /// <summary>훅 설치에 성공했는가</summary>
        public bool IsActive => _hook != IntPtr.Zero;

        /// <param name="action">PrtSc를 눌렀을 때 UI 스레드에서 실행할 동작</param>
        public PrintScreenHook(Dispatcher ui, Action action)
        {
            _ui = ui;
            _action = action;
            _proc = OnKey;

            // UI가 바쁠 때 키 입력이 느려지지 않도록 훅은 전용 스레드에서 돌린다
            using var ready = new ManualResetEventSlim();
            var thread = new Thread(() =>
            {
                _hookThread = Dispatcher.CurrentDispatcher;
                _hook = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, GetModuleHandle(null), 0);
                ready.Set();
                if (_hook == IntPtr.Zero) return;
                Dispatcher.Run();
                UnhookWindowsHookEx(_hook);
            })
            { IsBackground = true, Name = "PrintScreenHook" };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            ready.Wait();
        }

        private IntPtr OnKey(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && Marshal.ReadInt32(lParam) == VK_SNAPSHOT)
            {
                int msg = wParam.ToInt32();
                if (msg is WM_KEYDOWN or WM_SYSKEYDOWN)
                {
                    if (_swallowing) return 1;
                    if (!ModifierKeys.Any(k => (GetAsyncKeyState(k) & 0x8000) != 0))
                    {
                        _swallowing = true;
                        _ui.BeginInvoke(_action);
                        return 1;
                    }
                }
                else if (msg is WM_KEYUP or WM_SYSKEYUP && _swallowing)
                {
                    _swallowing = false;
                    return 1;
                }
            }
            return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
        }

        public void Dispose()
        {
            if (IsActive) _hookThread?.InvokeShutdown();
        }
    }
}
