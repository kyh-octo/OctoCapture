# OctoCapture

Windows용 무료 화면 캡쳐 / 녹화 도구입니다. 알캡쳐 스타일의 다양한 캡쳐 모드와 이미지 편집, 화면 녹화(MP4/GIF/WebP)를 지원합니다.

> A free screen capture & recording tool for Windows — multiple capture modes, built-in image editor, and screen recording to MP4/GIF/WebP.

## 다운로드

[Releases](../../releases) 페이지에서 최신 설치 파일(`OctoCapture-Setup-x.x.x.exe`)을 받아 실행하세요.
.NET 런타임 설치가 필요 없는 자체 포함(self-contained) 배포입니다.

## 주요 기능

### 캡쳐
- **직접 캡쳐** — 드래그로 영역 지정
- **창 캡쳐** — 마우스로 창을 골라 클릭
- **단위별 캡쳐** — 창 안의 컨트롤(버튼·패널 등) 단위 캡쳐
- **화면 캡쳐** — 모니터 단위 캡쳐 (멀티 모니터 지원)
- **전체 캡쳐** — 모든 모니터를 한 장으로
- **스크롤 캡쳐** — 긴 페이지를 자동 스크롤하며 이어붙이기
- 캡쳐 시작 시 화면이 정지(프리즈 프레임)되고, 상단의 **모드 바**로 캡쳐 방식을 즉시 전환하거나 취소할 수 있습니다 (드래그로 이동 가능). **[☰]**는 캡쳐를 취소하고 캡쳐 목록을 엽니다
- 모드 바의 **[⏺ 화면 녹화]** / 녹화 영역 지정 바의 **[📷 화면 캡쳐]**로 정지 화면을 유지한 채 캡쳐 ↔ 녹화 전환
- 직접 지정 시 커서 옆에 **픽셀 돋보기**(8배 확대, 커서 픽셀·좌표·선택 크기 표시)가 따라다녀 경계를 정확히 맞출 수 있습니다
- 캡쳐와 동시에 클립보드 복사, 캡쳐 목록에서 언제든 다시 저장/복사

### 이미지 편집 (메인 화면 즉석 편집)
- 캡쳐 목록에서 이미지를 선택하면 미리보기 영역이 바로 편집기가 됩니다 (알캡쳐 스타일)
- 펜, 직선, 화살표, 사각형, 원, 텍스트, **모자이크**, **자르기**
- 색상 팔레트, 굵기 조절, 실행취소(Ctrl+Z), **초기화**(편집 전부 취소), 확대/축소(Ctrl+휠)
- 저장하지 않은 편집은 다른 항목으로 이동해도 항목별로 기억됩니다 (프로그램 종료 시 사라짐)
- **[저장]** = 현재 캡쳐에 덮어쓰기, **[새 캡쳐 저장]** = 목록에 새 항목으로 추가
- 편집 중인 상태 그대로 **[복사]**(Ctrl+C) / **[파일 저장]**(Ctrl+S)

### 화면 녹화
- 녹화 영역 지정 방식 선택: **직접 지정 / 창 / 단위 / 전체 화면** (모드 바로 전환, 녹화 시작 전 [영역 변경]으로 재지정 가능)
- 녹화 시작/종료 (H.264 MP4), **시스템 소리 / 마이크** 포함 여부 선택
- 녹화 중 **일시정지 / 재개** (컨트롤 바 버튼, 트레이 메뉴, 단축키 `Ctrl+Shift+P`) — 일시정지 중엔 테두리가 주황색으로 바뀌고 경과 시간이 멈춥니다
- **[복사]**에서 **MP4 / GIF / WebP** 형식을 골라 파일로 클립보드 복사, **[파일 저장]**으로 MP4/GIF/WebP 저장
- 내장 플레이어로 재생 + 구간 편집: 타임라인의 **[ ] 핸들을 드래그**해 구간을 지정하고(드래그 중 해당 프레임 미리보기), **선택 구간 남기기(앞뒤 자르기)** 또는 **선택 구간 제거(중간 잘라내고 이어붙이기)** → [저장]=덮어쓰기 / [새 캡쳐 저장]=목록 추가
- GIF/WebP 변환용 ffmpeg는 최초 1회 자동 다운로드

### 편의 기능
- 전역 단축키 (모두 설정에서 변경 가능)
- **PrtSc 키로 캡쳐 화면 열기** (Windows 캡처 도구 대체, 설정에서 켜기)
- 트레이 최소화, 시작프로그램 등록
- 한국어 UI

## 기본 단축키

| 기능 | 단축키 |
|---|---|
| 직접 캡쳐 | `Ctrl+Shift+A` |
| 창 캡쳐 | `Ctrl+Shift+W` |
| 단위별 캡쳐 | `Ctrl+Shift+E` |
| 화면 캡쳐 | `Ctrl+Shift+M` |
| 전체 캡쳐 | `Ctrl+Shift+F` |
| 스크롤 캡쳐 | `Ctrl+Shift+L` |
| 녹화 시작/종료 | `Ctrl+Shift+R` |
| 녹화 일시정지/재개 | `Ctrl+Shift+P` |
| 메인 창 열기 | `Ctrl+Shift+O` |

## 소스에서 빌드

요구 사항: [.NET 10 SDK](https://dotnet.microsoft.com/download), Windows 10 2004 이상

```powershell
dotnet build OctoCapture.csproj          # 개발 빌드 (x64)
dotnet publish -p:PublishProfile=FolderProfile1   # 단일 파일 게시
```

설치 파일 생성 ([Inno Setup 6](https://jrsoftware.org/isdl.php) 필요):

```powershell
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1
```

원클릭 릴리즈: `release.bat`을 실행하면 Git 최신 커밋 기준으로 설치 파일 빌드 → GitHub 릴리스(태그 `v<버전>`) 생성 → octo-brain.com 배포 갱신까지 자동으로 진행됩니다. 커밋되지 않은 로컬 변경은 릴리즈에 포함되지 않습니다. 옵션은 `installerelease.ps1` 머리말 참고.

## 기술 스택

- C# / WPF (.NET 10, x64)
- [ScreenRecorderLib](https://github.com/sskodje/ScreenRecorderLib) — 화면 녹화 (Windows Graphics Capture + Media Foundation)
- [FFmpeg](https://ffmpeg.org/) — GIF/WebP 변환 (런타임 자동 다운로드)
- [Inno Setup](https://jrsoftware.org/isinfo.php) — 설치 파일

## 라이선스

[MIT License](LICENSE) © 2026 OctoBrain Softworks

제3자 라이선스 및 구성요소 고지는 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)를 참고하세요.
