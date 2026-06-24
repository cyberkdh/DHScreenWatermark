//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: SettingsWindow
//	History			: 2026-06-16 최초 작성
//				  2026-06-16 자동 맞춤(Auto Fit) 옵션 추가
//				  2026-06-16 자동 시작(Auto Start) 레지스트리 체크박스 추가
//				  2026-06-24 단축키(Hotkey) 설정 UI 추가
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Models;
using DHScreenWatermark.Services;
using DHScreenWatermark.ViewModels;
using System.ComponentModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DHScreenWatermark.Views
{
    public partial class SettingsWindow : Window
    {
        private readonly SettingsViewModel          _vm;
        private readonly WatermarkService           _service;
        private readonly WatermarkSettings          _original;          // 취소(Cancel) 시 복원용
        private readonly Action<WatermarkSettings>? _onHotkeyChanged;   // 핫키 재등록 콜백 / Hotkey re-register callback

        public SettingsWindow(WatermarkSettings current, WatermarkService service,
                              Action<WatermarkSettings>? onHotkeyChanged = null)
        {
            InitializeComponent();

            _service          = service;
            _original         = Clone(current);
            _vm               = new SettingsViewModel(current);
            _onHotkeyChanged  = onHotkeyChanged;

            DataContext = _vm;

            // ViewModel 속성이 변경될 때마다 미리보기(preview) 갱신 + Auto Fit 처리
            _vm.PropertyChanged += OnViewModelPropertyChanged;
            UpdatePreview();

            // 현재 자동 시작 등록 상태를 체크박스에 반영
            ChkAutoStart.IsChecked = AutoStartService.IsEnabled();
        }

        // ── 속성 변경 통합 핸들러 ─────────────────────────────────────────────

        // Auto Fit 대상 속성: 텍스트, 폰트, 글자 크기, 기울기가 바뀌면 타일 크기 재계산
        private static readonly string[] AutoFitTriggers =
            { nameof(SettingsViewModel.Text), nameof(SettingsViewModel.FontFamily),
              nameof(SettingsViewModel.FontSize), nameof(SettingsViewModel.Angle),
              nameof(SettingsViewModel.IsAutoFit) };

        private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (_vm.IsAutoFit && Array.IndexOf(AutoFitTriggers, e.PropertyName) >= 0)
                ApplyAutoFit();

            UpdatePreview();
        }

        // ── 자동 맞춤 (Auto Fit) ──────────────────────────────────────────────

        private void ApplyAutoFit()
        {
            try
            {
                // TextBlock을 측정(measure)하여 렌더링(rendering) 크기를 구한다
                var tb = new TextBlock
                {
                    Text       = _vm.Text,
                    FontFamily = new FontFamily(_vm.FontFamily),
                    FontSize   = _vm.FontSize,
                };
                tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

                double w = tb.DesiredSize.Width;
                double h = tb.DesiredSize.Height;

                // 회전(rotation) 각도에 따른 실제 바운딩 박스(bounding box) 계산
                // 회전된 직사각형의 축정렬 바운딩 박스 공식:
                //   rotW = |w·cos θ| + |h·sin θ|
                //   rotH = |w·sin θ| + |h·cos θ|
                double rad  = Math.Abs(_vm.Angle) * Math.PI / 180.0;
                double rotW = w * Math.Cos(rad) + h * Math.Sin(rad);
                double rotH = w * Math.Sin(rad) + h * Math.Cos(rad);

                const double Padding = 40;  // 타일 간 여백(gap)
                _vm.TileWidth  = Math.Round(rotW + Padding);
                _vm.TileHeight = Math.Round(rotH + Padding);
            }
            catch { }
        }

        // ── 미리보기 업데이트 ───────────────────────────────────────────────────

        private void UpdatePreview()
        {
            try
            {
                var settings = _vm.ToSettings();
                var color    = (Color)ColorConverter.ConvertFromString(settings.Color);

                var textBlock = new TextBlock
                {
                    Text                  = settings.Text,
                    FontFamily            = new FontFamily(settings.FontFamily),
                    FontSize              = settings.FontSize,
                    Foreground            = new SolidColorBrush(color),
                    Opacity               = settings.Opacity,
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    RenderTransform       = new RotateTransform(settings.Angle),
                };

                PreviewBorder.Background = new VisualBrush(textBlock)
                {
                    TileMode      = TileMode.Tile,
                    Viewport      = new Rect(0, 0, settings.TileWidth, settings.TileHeight),
                    ViewportUnits = BrushMappingMode.Absolute,
                    Stretch       = Stretch.None,
                };
            }
            catch
            {
                // 색상 파싱(parsing) 실패 등 — 미리보기 유지
            }
        }

        // ── 색상 선택 (ColorDialog) ────────────────────────────────────────────

        private void BtnColorPick_Click(object sender, RoutedEventArgs e)
        {
            // System.Windows.Forms.ColorDialog: 추가 NuGet 없이 시스템 색상 선택 다이얼로그 사용
            using var dlg = new System.Windows.Forms.ColorDialog
            {
                FullOpen    = true,
                AnyColor    = true,
                SolidColorOnly = true,
            };

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var c = dlg.Color;
                _vm.Color = $"#{c.R:X2}{c.G:X2}{c.B:X2}";
            }
        }

        // ── 자동 시작 (Auto Start) ────────────────────────────────────────────

        private void ChkAutoStart_Click(object sender, RoutedEventArgs e)
        {
            // 체크박스 클릭 즉시 레지스트리(registry) 등록/해제 — 별도 저장 불필요
            if (ChkAutoStart.IsChecked == true) AutoStartService.Enable();
            else                                AutoStartService.Disable();
        }

        // ── 버튼 이벤트 ───────────────────────────────────────────────────────

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            var settings = _vm.ToSettings();
            _service.UpdateSettings(settings);
            _onHotkeyChanged?.Invoke(settings);
            SettingsRepository.Save(settings);
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            var settings = _vm.ToSettings();
            _service.UpdateSettings(settings);
            _onHotkeyChanged?.Invoke(settings);
            SettingsRepository.Save(settings);
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // 원래 설정으로 복원 (저장하지 않음)
            _service.UpdateSettings(_original);
            Close();
        }

        // ── 단축키 (Hotkey) ──────────────────────────────────────────────────

        // TextBox에서 키 조합을 캡처해 ViewModel에 반영
        // e.Key == Key.System: Alt 조합 시 SystemKey에 실제 키가 담김
        private void TxtHotkey_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;

            var key = e.Key == Key.System ? e.SystemKey : e.Key;

            // Modifier 단독 입력은 무시 (Ctrl/Shift/Alt/Win 만 누른 경우)
            if (key == Key.LeftCtrl  || key == Key.RightCtrl  ||
                key == Key.LeftShift || key == Key.RightShift ||
                key == Key.LeftAlt   || key == Key.RightAlt   ||
                key == Key.LWin      || key == Key.RWin) return;

            var mods = Keyboard.Modifiers;
            uint fsModifiers = 0;
            if (mods.HasFlag(ModifierKeys.Control)) fsModifiers |= 0x0002;
            if (mods.HasFlag(ModifierKeys.Alt))     fsModifiers |= 0x0001;
            if (mods.HasFlag(ModifierKeys.Shift))   fsModifiers |= 0x0004;
            if (mods.HasFlag(ModifierKeys.Windows)) fsModifiers |= 0x0008;

            _vm.HotkeyModifiers = fsModifiers;
            _vm.HotkeyKey       = key.ToString();
        }

        // 초기화: 기본값 Ctrl+Shift+W 로 되돌리기
        private void BtnHotkeyReset_Click(object sender, RoutedEventArgs e)
        {
            _vm.HotkeyModifiers = 0x0006; // Ctrl+Shift
            _vm.HotkeyKey       = "W";
        }

        // ── 유틸리티 ──────────────────────────────────────────────────────────

        // 설정 깊은 복사 — Cancel 복원용 스냅샷 생성 / Deep copy settings for Cancel restore snapshot
        private static WatermarkSettings Clone(WatermarkSettings src) => new WatermarkSettings
        {
            Text             = src.Text,
            FontFamily       = src.FontFamily,
            FontSize         = src.FontSize,
            Color            = src.Color,
            Opacity          = src.Opacity,
            Angle            = src.Angle,
            TileWidth        = src.TileWidth,
            TileHeight       = src.TileHeight,
            IsVisible        = src.IsVisible,
            IsAutoFit        = src.IsAutoFit,
            CaptureExclusion = src.CaptureExclusion,
            HotkeyModifiers  = src.HotkeyModifiers,
            HotkeyKey        = src.HotkeyKey,
        };
    }
}
