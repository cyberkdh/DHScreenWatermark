//////////////////////////////////////////////////////////////////////////////////////////////////
//	Projects		: DHScreenWatermark
//	Author			: CYBERKDH(cyberkdh@hotmail.com, cyberkdh@gmail.com), AI(Claude)
//	Module			: App
//	History			: 2026-06-16 최초 작성
//				  2026-06-16 SettingsWindow 트레이 메뉴 항목 추가
//				  2026-06-16 시작 시 JSON 설정 불러오기 추가
//				  2026-06-24 전역 단축키(Ctrl+Shift+W) 추가
//	Copyrights		: Copyright ⓒCYBERKDH. All Rights Reserved.
//////////////////////////////////////////////////////////////////////////////////////////////////

using DHScreenWatermark.Helpers;
using DHScreenWatermark.Models;
using DHScreenWatermark.Services;
using DHScreenWatermark.Views;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Application = System.Windows.Application;

namespace DHScreenWatermark
{
    public partial class App : Application
    {
        private NotifyIcon?       _trayIcon;
        private WatermarkService? _watermarkService;
        private WatermarkSettings _settings = new WatermarkSettings();  // Load()로 교체됨
        private SettingsWindow?   _settingsWindow;  // 중복 열기 방지용
        private HotkeyService?    _hotkeyService;
        private Window?           _hotkeyWindow;    // 핫키 메시지 수신용 숨김 창

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 메인 창 없이 실행: 명시적 종료(OnExplicitShutdown)로 설정
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // 이전에 저장된 설정 불러오기 (없으면 기본값 사용)
            _settings = SettingsRepository.Load();

            _watermarkService = new WatermarkService(_settings);
            _watermarkService.Show();

            InitTrayIcon();
            InitHotkey();
        }

        // 시스템 트레이(system tray) 아이콘 및 우클릭 메뉴 초기화 / Initialize system tray icon and context menu
        private void InitTrayIcon()
        {
            _trayIcon = new NotifyIcon
            {
                Icon    = SystemIcons.Shield, // 방패 아이콘 사용 / Use built-in shield icon
                Visible = true,               // 트레이에 즉시 표시 / Show in tray immediately
                Text    = "DHScreenWatermark",// 마우스 오버 툴팁 / Tooltip text on hover
            };

            var menu         = new ContextMenuStrip();
            var menuToggle   = new ToolStripMenuItem("워터마크 켜기 / 끄기 (Toggle) [ON]"); // 현재 상태를 [] 안에 표시 / Shows current state in brackets
            var menuSettings = new ToolStripMenuItem("설정 (Settings)...");
            var menuExit     = new ToolStripMenuItem("종료 (Exit)");

            menuToggle.Click += (s, e) =>
            {
                _watermarkService?.Toggle(); // 표시 ↔ 숨김 전환 / Toggle watermark visibility
                menuToggle.Text = (_watermarkService?.IsVisible == true)
                    ? "워터마크 켜기 / 끄기 (Toggle) [ON]"
                    : "워터마크 켜기 / 끄기 (Toggle) [OFF]";
            };

            menuSettings.Click += (s, e) => OpenSettingsWindow(); // 설정 창 열기 / Open settings window

            menuExit.Click += (s, e) =>
            {
                _trayIcon!.Visible = false;   // 트레이 아이콘 먼저 숨김 / Hide tray icon before exit
                _watermarkService?.Dispose(); // 이벤트 구독 해제 + 오버레이 닫기 / Unsubscribe events and close overlays
                Shutdown();                   // 앱 종료 / Shut down the application
            };

            menu.Items.Add(menuToggle);
            menu.Items.Add(menuSettings);
            menu.Items.Add(new ToolStripSeparator()); // 구분선 / Separator line
            menu.Items.Add(menuExit);

            _trayIcon.ContextMenuStrip = menu;

            // 트레이 아이콘 더블클릭으로도 설정 창 열기 / Double-click tray icon also opens settings
            _trayIcon.DoubleClick += (s, e) => OpenSettingsWindow();
        }

        // 설정 창 열기 — 중복 열기 방지(싱글톤 패턴) / Open settings window — prevent duplicates (singleton pattern)
        private void OpenSettingsWindow()
        {
            if (_settingsWindow != null)  // 이미 열려 있으면 포커스만 이동 / If already open, just bring to front
            {
                _settingsWindow.Activate();
                return;
            }

            _settingsWindow = new SettingsWindow(_settings, _watermarkService!, OnHotkeySettingsChanged);
            _settingsWindow.Closed += (s, e) => _settingsWindow = null; // 닫히면 참조 해제 / Clear reference on close
            _settingsWindow.Show();
        }

        // 전역 단축키 등록 — 설정(WatermarkSettings)에서 키 조합을 읽는다.
        // RegisterHotKey는 창 핸들(HWND)이 필요하므로 숨김 보조 창을 사용한다.
        private void InitHotkey()
        {
            _hotkeyWindow = new Window
            {
                Width = 0, Height = 0,
                WindowStyle = System.Windows.WindowStyle.None,
                ShowInTaskbar = false,
            };
            // Show() → Hide() 순서로 HWND를 먼저 생성한 뒤 숨긴다.
            // Visibility=Hidden을 Show() 이전에 설정하면 HwndSource가 null이 되어 훅(hook)이 연결되지 않는다.
            _hotkeyWindow.Show();
            _hotkeyWindow.Hide();

            _hotkeyService = new HotkeyService();

            if (!TryRegisterHotkey(_settings))
            {
                ShowHotkeyConflictWarning(_settings);
                return;
            }

            _hotkeyService.HotkeyPressed += (s, e) => OnHotkeyPressed();
        }

        // 설정 변경 시 핫키 재등록 — SettingsWindow에서 Apply/OK 시 호출
        private void OnHotkeySettingsChanged(WatermarkSettings settings)
        {
            if (_hotkeyService == null) return;

            if (!System.Enum.TryParse<Key>(settings.HotkeyKey, out var key)) return;
            uint vk = (uint)KeyInterop.VirtualKeyFromKey(key);

            if (!_hotkeyService.Reregister(settings.HotkeyModifiers, vk))
                ShowHotkeyConflictWarning(settings);
        }

        private bool TryRegisterHotkey(WatermarkSettings settings)
        {
            if (!System.Enum.TryParse<Key>(settings.HotkeyKey, out var key)) return false;
            uint vk = (uint)KeyInterop.VirtualKeyFromKey(key);
            return _hotkeyService!.Register(_hotkeyWindow!, settings.HotkeyModifiers, vk);
        }

        private void ShowHotkeyConflictWarning(WatermarkSettings settings)
        {
            System.Windows.MessageBox.Show(
                $"단축키({settings.HotkeyKey})를 등록할 수 없습니다.\n다른 프로그램이 이미 사용 중일 수 있습니다.",
                "DHScreenWatermark", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void OnHotkeyPressed()
        {
            _watermarkService?.Toggle();
            if (_trayIcon?.ContextMenuStrip?.Items[0] is ToolStripMenuItem menuToggle)
                menuToggle.Text = (_watermarkService?.IsVisible == true)
                    ? "워터마크 켜기 / 끄기 (Toggle) [ON]"
                    : "워터마크 켜기 / 끄기 (Toggle) [OFF]";
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _hotkeyService?.Dispose();
            _hotkeyWindow?.Close();
            _trayIcon?.Dispose();
            base.OnExit(e);
        }
    }
}
