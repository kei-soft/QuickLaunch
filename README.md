# QuickLaunch

앱·파일·폴더를 등록해 두고 검색해서 바로 실행하는 WPF 런처.

## 🚀 빠른 시작 (5분)

**준비물**: Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

이 프로젝트는 공용 테마(`..\_Shared\ZipRushTheme`)를 링크로 가져오므로, 폴더가 아래처럼 나란히 있어야 합니다.

```
<작업폴더>\
├─ _Shared\ZipRushTheme\   ← 공용 테마
└─ QuickLaunch\            ← 이 저장소
```

```powershell
cd <작업폴더>\QuickLaunch
dotnet build -c Release
dotnet run -c Release
```

실행 파일: `bin\Release\net10.0-windows\QuickLaunch.exe`

- 검색창에 입력 → `Enter` 로 첫 결과 실행, `Esc` 로 검색어 지우기
- 목록에서 `Enter` 실행, `Delete` 삭제
- 데이터는 `%APPDATA%\QuickLaunch\data.json` 한 파일에 저장됩니다.

> `..\_Shared` 가 없으면 `BG1002: ZipRushTheme.xaml 파일을 찾을 수 없습니다` 오류로 빌드가 실패합니다.
