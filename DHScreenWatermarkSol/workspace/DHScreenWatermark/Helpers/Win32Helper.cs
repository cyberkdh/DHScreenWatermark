//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: Win32Helper
//	History			: 2026-06-16 최초 작성
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Runtime.InteropServices;

namespace DHScreenWatermark.Helpers
{
    public static class Win32Helper
    {
        // 캡처 방지(capture prevention) - SetWindowDisplayAffinity
        // WDA_EXCLUDEFROMCAPTURE: Windows 10 2004(버전 2004) 이상에서 화면 캡처 제외
        [DllImport("user32.dll")]
        public static extern bool SetWindowDisplayAffinity(IntPtr hwnd, uint dwAffinity);

        public const uint WDA_NONE              = 0x00000000; // 캡처 방지 해제 / Disable capture protection
        public const uint WDA_MONITOR           = 0x00000001; // 물리 모니터에만 표시(구버전 호환) / Physical monitor only — legacy fallback
        public const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011; // 캡처 도구에서 제외(Win10 2004+) / Exclude from screen capture (Win10 2004+)

        // 창 확장 스타일 읽기/쓰기 — Alt+Tab 제외, 포커스 획득 방지에 사용
        // Read/write window extended style — used to exclude from Alt+Tab and prevent focus
        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public const int GWL_EXSTYLE     = -20;         // 확장 스타일 인덱스 / Extended style index
        public const int WS_EX_TOOLWINDOW = 0x00000080; // Alt+Tab 목록에서 제외 / Exclude from Alt+Tab task switcher
        public const int WS_EX_NOACTIVATE = 0x08000000; // 클릭해도 포커스 받지 않음 / Window does not gain focus on click

        // 전역 단축키(global hotkey) 등록/해제
        // id  : 애플리케이션 내 고유 식별자 (0x0000~0xBFFF)
        // fsModifiers: MOD_* 플래그 조합
        // vk  : 가상 키 코드 (Virtual-Key code)
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public const uint MOD_ALT     = 0x0001; // Alt
        public const uint MOD_CONTROL = 0x0002; // Ctrl
        public const uint MOD_SHIFT   = 0x0004; // Shift
        public const uint MOD_WIN     = 0x0008; // Win
        public const uint MOD_NOREPEAT = 0x4000; // 키를 누르고 있어도 반복 발생 안 함

        public const int WM_HOTKEY = 0x0312; // 핫키 발생 시 윈도우 메시지 코드
    }
}
