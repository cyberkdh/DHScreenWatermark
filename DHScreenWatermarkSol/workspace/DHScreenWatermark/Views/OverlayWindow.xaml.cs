//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: OverlayWindow
//	History			: 2026-06-16 최초 작성
//				  2026-06-16 멀티 모니터(multi-monitor) 대응 — CoverScreen 추가
//				  2026-06-16 캡처 방지(capture prevention) — Loaded 시 자동 적용
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Helpers;
using DHScreenWatermark.Models;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace DHScreenWatermark.Views
{
    public partial class OverlayWindow : Window
    {
        public OverlayWindow(WatermarkSettings settings)
        {
            InitializeComponent();

            Loaded += (s, e) =>
            {
                ApplyWindowStyle();
                ApplyWatermark(settings);
                SetCaptureExclusion(settings.CaptureExclusion);
            };
        }

        // 특정 모니터(screen)를 덮도록 위치/크기 설정
        // bounds     : Screen.Bounds (물리 픽셀 단위)
        // dpiScaleX/Y: 물리 픽셀 → WPF 논리 단위 변환 배율 (96 DPI 기준)
        public void CoverScreen(System.Drawing.Rectangle bounds, double dpiScaleX, double dpiScaleY)
        {
            Left   = bounds.Left   / dpiScaleX;
            Top    = bounds.Top    / dpiScaleY;
            Width  = bounds.Width  / dpiScaleX;
            Height = bounds.Height / dpiScaleY;
        }

        // Win32 확장 스타일: Alt+Tab 목록 제외, 포커스 획득 방지
        private void ApplyWindowStyle()
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            int exStyle = Win32Helper.GetWindowLong(hwnd, Win32Helper.GWL_EXSTYLE);
            Win32Helper.SetWindowLong(hwnd, Win32Helper.GWL_EXSTYLE,
                exStyle | Win32Helper.WS_EX_TOOLWINDOW | Win32Helper.WS_EX_NOACTIVATE);
        }

        // VisualBrush를 이용한 타일(tile) 반복 워터마크 렌더링
        private void ApplyWatermark(WatermarkSettings settings)
        {
            var color = (Color)ColorConverter.ConvertFromString(settings.Color);

            var textBlock = new System.Windows.Controls.TextBlock
            {
                Text            = settings.Text,
                FontFamily      = new FontFamily(settings.FontFamily),
                FontSize        = settings.FontSize,
                Foreground      = new SolidColorBrush(color),
                Opacity         = settings.Opacity,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new RotateTransform(settings.Angle),
            };

            // VisualBrush: 하나의 Visual을 지정된 크기(Viewport)로 타일 반복
            var brush = new VisualBrush(textBlock)
            {
                TileMode      = TileMode.Tile,
                Viewport      = new Rect(0, 0, settings.TileWidth, settings.TileHeight),
                ViewportUnits = BrushMappingMode.Absolute,
                Stretch       = Stretch.None,
            };

            RootGrid.Background = brush;
        }

        // 캡처 방지(capture prevention) 활성화/비활성화
        // WDA_EXCLUDEFROMCAPTURE : Windows 10 2004(빌드 19041) 이상에서 캡처 도구에서 제외
        // WDA_MONITOR            : 구버전 호환 — 물리 모니터에만 표시, 캡처/RDP 제외
        public void SetCaptureExclusion(bool exclude)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            if (!exclude) { Win32Helper.SetWindowDisplayAffinity(hwnd, Win32Helper.WDA_NONE); return; }

            // Windows 10 2004+ 이면 EXCLUDEFROMCAPTURE, 그 이전이면 MONITOR로 폴백(fallback)
            bool isWin10_2004 = System.Environment.OSVersion.Version >= new System.Version(10, 0, 19041);
            var affinity = isWin10_2004 ? Win32Helper.WDA_EXCLUDEFROMCAPTURE : Win32Helper.WDA_MONITOR;
            Win32Helper.SetWindowDisplayAffinity(hwnd, affinity);
        }
    }
}
