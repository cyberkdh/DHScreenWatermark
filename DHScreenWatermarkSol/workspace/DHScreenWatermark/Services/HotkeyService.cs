//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: HotkeyService
//	History			: 2026-06-24 최초 작성
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Helpers;
using System;
using System.Windows;
using System.Windows.Interop;

namespace DHScreenWatermark.Services
{
    // 전역 단축키(global hotkey) 등록 및 WM_HOTKEY 메시지 수신 서비스
    // RegisterHotKey: 시스템 전체에서 키 조합을 이 앱이 독점 수신
    // HwndSource.AddHook: WPF 메시지 루프에 WM_HOTKEY 핸들러 삽입
    public class HotkeyService : IDisposable
    {
        private const int HotkeyId = 0x3A1D; // 충돌 회피용 임의 고유 ID

        private HwndSource? _source;

        // 등록된 핫키가 눌렸을 때 발생하는 이벤트
        public event EventHandler? HotkeyPressed;

        // window: 메시지를 수신할 WPF 창 (숨김 창이어도 무방)
        // modifiers: MOD_CONTROL | MOD_SHIFT 등 Win32Helper.MOD_* 조합
        // vk: 가상 키 코드 (예: 'W' = 0x57)
        public bool Register(Window window, uint modifiers, uint vk)
        {
            var helper = new WindowInteropHelper(window);
            _source = HwndSource.FromHwnd(helper.Handle);
            _source?.AddHook(OnMessage);

            return Win32Helper.RegisterHotKey(helper.Handle, HotkeyId, modifiers | Win32Helper.MOD_NOREPEAT, vk);
        }

        // 키 조합 변경 — 기존 등록 해제 후 새 키 조합으로 재등록
        public bool Reregister(uint modifiers, uint vk)
        {
            if (_source == null) return false;
            Win32Helper.UnregisterHotKey(_source.Handle, HotkeyId);
            return Win32Helper.RegisterHotKey(_source.Handle, HotkeyId, modifiers | Win32Helper.MOD_NOREPEAT, vk);
        }

        public void Dispose()
        {
            _source?.RemoveHook(OnMessage);

            if (_source != null)
                Win32Helper.UnregisterHotKey(_source.Handle, HotkeyId);

            _source = null;
        }

        // WPF 메시지 훅(hook) — WM_HOTKEY 수신 시 이벤트 발생
        private IntPtr OnMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == Win32Helper.WM_HOTKEY && wParam.ToInt32() == HotkeyId)
            {
                HotkeyPressed?.Invoke(this, EventArgs.Empty);
                handled = true;
            }
            return IntPtr.Zero;
        }
    }
}
