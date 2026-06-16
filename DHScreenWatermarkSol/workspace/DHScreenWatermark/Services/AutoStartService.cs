//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: AutoStartService
//	History			: 2026-06-16 최초 작성
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using Microsoft.Win32;
using System;
using System.Reflection;

namespace DHScreenWatermark.Services
{
    // Windows 시작 시 자동 실행 등록/해제
    // 레지스트리(registry) 경로: HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run
    // HKCU(HKEY_CURRENT_USER): 현재 사용자 전용 — 관리자 권한 불필요
    public static class AutoStartService
    {
        private const string RegistryKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName         = "DHScreenWatermark";

        // 현재 자동 시작 등록 여부 확인
        public static bool IsEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: false);
            return key?.GetValue(AppName) != null;
        }

        // 자동 시작 등록 — 현재 실행 파일(exe) 경로를 레지스트리에 기록
        public static void Enable()
        {
            var exePath = Assembly.GetExecutingAssembly().Location;

            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: true);
            key?.SetValue(AppName, $"\"{exePath}\"");
        }

        // 자동 시작 해제 — 레지스트리 값 삭제
        public static void Disable()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: true);
            key?.DeleteValue(AppName, throwOnMissingValue: false);
        }

        // 토글: 등록 ↔ 해제
        public static void Toggle()
        {
            if (IsEnabled()) Disable();
            else             Enable();
        }
    }
}
