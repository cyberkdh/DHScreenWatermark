//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: DpiHelper
//	History			: 2026-06-16 최초 작성
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using System;

namespace DHScreenWatermark.Helpers
{
    // DPI(Dots Per Inch) 변환 헬퍼
    // WPF는 96 DPI 기준의 논리 단위(device-independent unit)를 사용한다.
    // Screen.Bounds는 물리 픽셀(physical pixel) 단위이므로 변환이 필요하다.
    public static class DpiHelper
    {
        // 시스템 DPI 배율(scale factor) 반환: 96 DPI 기준 (예: 150% = 1.5)
        public static (double X, double Y) GetSystemDpiScale()
        {
            using var g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero);
            return (g.DpiX / 96.0, g.DpiY / 96.0);
        }
    }
}
