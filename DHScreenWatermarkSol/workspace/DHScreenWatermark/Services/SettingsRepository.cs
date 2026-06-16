//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: SettingsRepository
//	History			: 2026-06-16 최초 작성
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Models;
using System;
using System.IO;
using System.Runtime.Serialization.Json;

namespace DHScreenWatermark.Services
{
    // 워터마크 설정(WatermarkSettings)을 JSON 파일로 저장/불러오기
    // 저장 위치: %APPDATA%\DHScreenWatermark\settings.json
    public static class SettingsRepository
    {
        private static readonly string SettingsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DHScreenWatermark");

        public static readonly string FilePath = Path.Combine(SettingsDir, "settings.json");

        private static readonly DataContractJsonSerializer Serializer =
            new DataContractJsonSerializer(typeof(WatermarkSettings));

        // 설정을 JSON 파일로 저장
        public static void Save(WatermarkSettings settings)
        {
            Directory.CreateDirectory(SettingsDir);
            using var stream = File.Create(FilePath);
            Serializer.WriteObject(stream, settings);
        }

        // JSON 파일에서 설정 불러오기
        // 파일이 없거나 손상된 경우 기본값(default) 반환
        public static WatermarkSettings Load()
        {
            if (!File.Exists(FilePath))
                return new WatermarkSettings();

            try
            {
                using var stream = File.OpenRead(FilePath);
                return (WatermarkSettings?)Serializer.ReadObject(stream)
                       ?? new WatermarkSettings();
            }
            catch
            {
                return new WatermarkSettings();
            }
        }
    }
}
