# QuickLaunch

폴더 · 웹 주소 · 파일/프로그램을 한곳에 등록해 두고 검색해서 바로 실행하는 Windows용 WPF 런처입니다.

## 🚀 빠른 시작 (5분)

**준비물**: Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

이 프로젝트는 공용 테마(`..\_Shared\ZipRushTheme`)를 링크로 가져오므로, 폴더가 아래처럼 나란히 있어야 합니다. 테마(`ZipRushTheme.xaml`, `ZipRushDark.cs`)는 이 저장소에 포함되어 있지 않습니다.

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

## 기능

- **실행**: 항목 클릭, 목록에서 Enter, 검색창에서 Enter(첫 결과 실행)
- **검색**: 이름 · 대상(경로/주소) · 그룹을 대소문자 구분 없이 필터링
- **그룹**: 그룹별로 묶어 접고 펼치기 (그룹을 비워 두면 "기본")
- **추가 방법**
  - 사이드바의 `추가` 버튼
  - 탐색기에서 폴더·파일을 창에 끌어다 놓기
  - 브라우저의 `http(s)` 링크 텍스트를 끌어다 놓기
- **편집 창**: 파일/폴더 찾아보기, 이름 자동 채움, 실행 인자(Args) 지정
  - 탐색기 "경로로 복사"의 따옴표 자동 제거
  - `www.naver.com`처럼 스킴 없는 주소는 `https://` 자동 보정
- **우클릭 메뉴**: 실행 / 편집 / 탐색기에서 위치 보기 / 삭제 (삭제는 목록에서만, 실제 파일은 지우지 않음)
- **아이콘**: 탐색기와 동일한 연결 아이콘 표시, 웹 주소는 글리프로 대체
- **라이트/다크 테마** 전환 (설정 저장)

## 데이터 저장

`%APPDATA%\QuickLaunch\data.json` 한 파일에 항목과 설정이 저장됩니다.

```json
{
  "DarkMode": false,
  "Items": [
    { "Name": "문서", "Target": "C:\\Users\\me\\Documents", "Args": "", "Group": "폴더" },
    { "Name": "naver.com", "Target": "https://www.naver.com", "Args": "", "Group": "" }
  ]
}
```

파일이 없거나 손상되면 빈 목록으로 시작합니다.

## 소스 구성

| 파일 | 설명 |
|---|---|
| `Data.cs` | `Item`(실행 · 탐색기 열기 · 아이콘 추출)과 `Data`(JSON 로드/저장) |
| `MainWindow.xaml(.cs)` | 검색, 그룹 목록, 우클릭 메뉴, 드래그앤드롭, 테마 전환 |
| `EditDialog.xaml(.cs)` | 항목 추가/편집 대화상자 |
| `App.xaml(.cs)` | 앱 진입점, 공용 테마 병합 |
| `QuickLaunch.csproj` | 프로젝트 설정, 공용 테마 링크 |
| `app.ico` | 앱 아이콘 |

항목 종류는 별도 필드 없이 `Target`에 `://`가 있으면 웹 주소, 아니면 경로로 판단합니다.
