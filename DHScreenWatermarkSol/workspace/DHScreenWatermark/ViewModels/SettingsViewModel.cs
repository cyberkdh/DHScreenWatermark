//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: SettingsViewModel
//	History			: 2026-06-16 최초 작성
//				  2026-06-16 자동 맞춤(Auto Fit) 옵션 추가
//				  2026-06-24 전역 단축키(hotkey) 속성 추가
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DHScreenWatermark.ViewModels
{
    // MVVM 패턴 뷰모델(ViewModel)
    // INotifyPropertyChanged: 속성 변경을 View(XAML)에 자동으로 통보
    public class SettingsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _text;             // 워터마크 텍스트 / Watermark text
        private string _fontFamily;       // 폰트 이름 / Font family name
        private double _fontSize;         // 글자 크기 / Font size in points
        private string _color;            // 색상 HEX 문자열 / Color as #RRGGBB hex string
        private double _opacity;          // 불투명도 0.0~1.0 / Opacity value (raw double)
        private double _angle;            // 기울기(도) / Rotation angle in degrees
        private double _tileWidth;        // 타일 가로 간격(px) / Tile repeat width in pixels
        private double _tileHeight;       // 타일 세로 간격(px) / Tile repeat height in pixels
        private bool   _isAutoFit;        // 자동 맞춤 활성 여부 / Whether auto-fit is enabled
        private bool   _captureExclusion; // 캡처 방지 여부 / Whether capture exclusion is enabled
        private uint   _hotkeyModifiers;  // Win32 MOD_* 플래그 조합 / Win32 MOD_* modifier flags
        private string _hotkeyKey;        // WPF Key 열거형 이름 / WPF Key enum name (e.g. "W", "F5")

        // WatermarkSettings 모델에서 ViewModel 초기화 / Initialize ViewModel from WatermarkSettings model
        public SettingsViewModel(WatermarkSettings src)
        {
            _text             = src.Text;
            _fontFamily       = src.FontFamily;
            _fontSize         = src.FontSize;
            _color            = src.Color;
            _opacity          = src.Opacity;
            _angle            = src.Angle;
            _tileWidth        = src.TileWidth;
            _tileHeight       = src.TileHeight;
            _isAutoFit        = src.IsAutoFit;
            _captureExclusion = src.CaptureExclusion;
            _hotkeyModifiers  = src.HotkeyModifiers;
            _hotkeyKey        = src.HotkeyKey;
        }

        // 워터마크 텍스트 / Watermark display text
        public string Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }

        // 폰트 이름 / Font family name (e.g. "Arial", "맑은 고딕")
        public string FontFamily
        {
            get => _fontFamily;
            set { _fontFamily = value; OnPropertyChanged(); }
        }

        // 글자 크기(pt) / Font size in points
        public double FontSize
        {
            get => _fontSize;
            set { _fontSize = value; OnPropertyChanged(); }
        }

        // 색상 HEX 문자열 / Color as #RRGGBB hex string
        public string Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        // 불투명도 0.0~1.0 (내부 저장값) / Raw opacity value 0.0–1.0 (internal storage)
        public double Opacity
        {
            get => _opacity;
            set { _opacity = value; OnPropertyChanged(); }
        }

        // Slider 표시용 1~100 정수 %; Opacity와 양방향 동기화 / UI slider value 1–100%, synced with Opacity
        public int OpacityPercent
        {
            get => (int)(_opacity * 100);
            set { _opacity = value / 100.0; OnPropertyChanged(); OnPropertyChanged(nameof(Opacity)); }
        }

        // 기울기(도) / Rotation angle in degrees (-90 ~ 90)
        public double Angle
        {
            get => _angle;
            set { _angle = value; OnPropertyChanged(); }
        }

        // 타일 가로 반복 간격(px) / Tile repeat width in pixels
        public double TileWidth
        {
            get => _tileWidth;
            set { _tileWidth = value; OnPropertyChanged(); }
        }

        // 타일 세로 반복 간격(px) / Tile repeat height in pixels
        public double TileHeight
        {
            get => _tileHeight;
            set { _tileHeight = value; OnPropertyChanged(); }
        }

        // 자동 맞춤 ON이면 타일 슬라이더 비활성화 / Disable tile sliders when auto-fit is on
        public bool IsAutoFit
        {
            get => _isAutoFit;
            set { _isAutoFit = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsTileManual)); }
        }

        // IsAutoFit의 반전값 — 슬라이더 IsEnabled 바인딩용 / Inverse of IsAutoFit for slider IsEnabled binding
        public bool IsTileManual => !_isAutoFit;

        // 캡처 방지 여부 / Whether capture exclusion is enabled
        public bool CaptureExclusion
        {
            get => _captureExclusion;
            set { _captureExclusion = value; OnPropertyChanged(); }
        }

        // 단축키 Modifier 플래그 / Hotkey modifier flags (Win32 MOD_* combination)
        public uint HotkeyModifiers
        {
            get => _hotkeyModifiers;
            set { _hotkeyModifiers = value; OnPropertyChanged(); OnPropertyChanged(nameof(HotkeyDisplay)); }
        }

        // 단축키 키 이름 / Hotkey key name (WPF Key enum name, e.g. "W", "F5")
        public string HotkeyKey
        {
            get => _hotkeyKey;
            set { _hotkeyKey = value; OnPropertyChanged(); OnPropertyChanged(nameof(HotkeyDisplay)); }
        }

        // TextBox 표시용 — "Ctrl+Shift+W" 형식 / Display string for TextBox — "Ctrl+Shift+W" format
        public string HotkeyDisplay
        {
            get
            {
                var parts = new List<string>();
                if ((_hotkeyModifiers & 0x0002) != 0) parts.Add("Ctrl");
                if ((_hotkeyModifiers & 0x0008) != 0) parts.Add("Win");
                if ((_hotkeyModifiers & 0x0001) != 0) parts.Add("Alt");
                if ((_hotkeyModifiers & 0x0004) != 0) parts.Add("Shift");
                if (!string.IsNullOrEmpty(_hotkeyKey)) parts.Add(_hotkeyKey);
                return string.Join("+", parts);
            }
        }

        // 현재 ViewModel 상태를 WatermarkSettings 모델로 변환 / Convert current ViewModel state to WatermarkSettings model
        public WatermarkSettings ToSettings() => new WatermarkSettings
        {
            Text             = _text,
            FontFamily       = _fontFamily,
            FontSize         = _fontSize,
            Color            = _color,
            Opacity          = _opacity,
            Angle            = _angle,
            TileWidth        = _tileWidth,
            TileHeight       = _tileHeight,
            IsVisible        = true,
            IsAutoFit        = _isAutoFit,
            CaptureExclusion = _captureExclusion,
            HotkeyModifiers  = _hotkeyModifiers,
            HotkeyKey        = _hotkeyKey,
        };

        // CallerMemberName: 호출한 속성 이름을 컴파일 타임에 자동 주입 / CallerMemberName injects the calling property name at compile time
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
