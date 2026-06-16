//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: WatermarkService
//	History			: 2026-06-16 최초 작성
//				  2026-06-16 멀티 모니터(multi-monitor) 대응 — 모니터별 OverlayWindow 생성
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Helpers;
using DHScreenWatermark.Models;
using DHScreenWatermark.Views;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Forms;
using Application = System.Windows.Application;

namespace DHScreenWatermark.Services
{
    // 워터마크 오버레이(overlay) 창의 생성/표시/숨김을 관리
    // 모니터별로 OverlayWindow 인스턴스(instance)를 하나씩 생성한다.
    public class WatermarkService
    {
        private readonly List<OverlayWindow> _overlays = new List<OverlayWindow>();
        private WatermarkSettings _settings;

        public bool IsVisible => _overlays.Count > 0;

        public WatermarkService(WatermarkSettings settings)
        {
            _settings = settings;

            // 모니터 연결/해제(DisplaySettingsChanged) 이벤트 구독
            // 모니터 구성이 바뀌면 오버레이를 재생성한다.
            SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
        }

        public void Show()
        {
            if (IsVisible) return;

            var (dpiX, dpiY) = DpiHelper.GetSystemDpiScale();

            foreach (var screen in Screen.AllScreens)
            {
                var window = new OverlayWindow(_settings);
                window.CoverScreen(screen.Bounds, dpiX, dpiY);
                _overlays.Add(window);
                window.Show();
            }
        }

        public void Hide()
        {
            foreach (var w in _overlays)
                w.Close();
            _overlays.Clear();
        }

        public void Toggle()
        {
            if (IsVisible) Hide();
            else           Show();
        }

        public void UpdateSettings(WatermarkSettings settings)
        {
            _settings = settings;
            if (IsVisible)
            {
                Hide();
                Show();
            }
        }

        // 모니터 구성 변경 시 UI 스레드(thread)에서 오버레이 재생성
        private void OnDisplaySettingsChanged(object? sender, System.EventArgs e)
        {
            if (!IsVisible) return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                Hide();
                Show();
            });
        }

        public void Dispose()
        {
            SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
            Hide();
        }
    }
}
