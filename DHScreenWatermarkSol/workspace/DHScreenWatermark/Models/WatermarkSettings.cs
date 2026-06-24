//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: WatermarkSettings
//	History			: 2026-06-16 최초 작성
//				  2026-06-16 DataContract 직렬화(serialization) 어트리뷰트 추가
//				  2026-06-16 CaptureExclusion 필드 추가
//				  2026-06-24 HotkeyModifiers, HotkeyKey 필드 추가
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using System.Runtime.Serialization;

namespace DHScreenWatermark.Models
{
    // DataContractJsonSerializer 직렬화를 위한 어트리뷰트(attribute)
    // NuGet 없이 .NET Framework 4.8 내장 직렬화 사용
    [DataContract]
    public class WatermarkSettings
    {
        [DataMember] public string Text       { get; set; } = "CONFIDENTIAL"; // 워터마크 텍스트 / Watermark display text
        [DataMember] public string FontFamily { get; set; } = "Arial";        // 폰트 이름 / Font family name
        [DataMember] public double FontSize   { get; set; } = 36;             // 글자 크기(pt) / Font size in points
        [DataMember] public string Color      { get; set; } = "#808080";      // 색상(HEX) / Color in hex string (#RRGGBB)
        [DataMember] public double Opacity    { get; set; } = 0.15;           // 불투명도 0.0~1.0 / Opacity (0=transparent, 1=opaque)
        [DataMember] public double Angle      { get; set; } = -30;            // 기울기(도) / Rotation angle in degrees
        [DataMember] public double TileWidth  { get; set; } = 300;            // 타일 반복 가로 간격(px) / Tile repeat width in pixels
        [DataMember] public double TileHeight { get; set; } = 200;            // 타일 반복 세로 간격(px) / Tile repeat height in pixels
        [DataMember] public bool   IsVisible  { get; set; } = true;           // 워터마크 표시 여부 / Whether watermark is visible
        [DataMember] public bool   IsAutoFit  { get; set; } = false;          // 텍스트 크기에 맞게 타일 자동 계산 / Auto-calculate tile size from text bounds

        // ON: 스크린샷·캡처 도구에서 워터마크 제외 / Exclude watermark from screen capture tools
        // OFF(기본): 캡처에도 표시 — 보안 워터마크 용도 / Include in capture (default, for security watermark)
        [DataMember] public bool   CaptureExclusion { get; set; } = false;

        // 전역 단축키(global hotkey) 설정
        // HotkeyModifiers: Win32 MOD_* 플래그 조합 (0x0002=Ctrl, 0x0004=Shift, 0x0001=Alt, 0x0008=Win)
        // HotkeyKey      : WPF Key 열거형(enum) 이름 문자열 (예: "W", "F5")
        [DataMember] public uint   HotkeyModifiers { get; set; } = 0x0006; // Ctrl+Shift
        [DataMember] public string HotkeyKey       { get; set; } = "W";
    }
}
