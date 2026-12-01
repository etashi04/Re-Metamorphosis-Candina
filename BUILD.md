# 설치기 소스 빌드

Windows x64와 .NET Framework 4.x 컴파일러가 필요합니다. build_installer.ps1은 이 폴더를 기준으로 입력을 찾습니다.

게임 파일·패치 데이터와 게임 이미지 자산은 Git 소스에 포함하지 않습니다. 동일 버전 자동판에서 extract_build_inputs.ps1로 검증된 빌드 입력을 추출한 뒤 다음 명령을 실행합니다.

```powershell
.\extract_build_inputs.ps1 -InstallerPath '자동판에서 압축 해제한 설치 EXE 경로'
.\build_installer.ps1
```

payload.zip, KR_배지아이콘.ico, Steam_세로캡슐.jpg가 입력이며 추출 시 원본 배포 EXE와 각 입력의 SHA-256을 검사합니다. manifest.json과 patched-files.tsv는 엔진 출력과 화면 완료 검사에 각각 사용되며 반드시 같은 5개 파일·해시를 유지해야 합니다. 컴파일러의 PE 타임스탬프로 재빌드 EXE 전체 해시는 달라질 수 있습니다.

지원 빌드의 원본 게임에서 격리 설치·복구 검사를 통과한 결과만 배포하세요. 전체 게임 파일이나 개인 세이브·로그를 저장소에 추가하지 마세요.

## 배포 ZIP 생성

Python 3에서 `package_release.py --installer <검증한 EXE> --output <빈 출력 폴더>`를 실행하면 자동판·수동판 ZIP과 SHA256SUMS.txt를 만듭니다. 입력 payload의 전체 파일·해시를 manifest 및 완료 검사 목록과 대조합니다. 안내문은 README_자동.txt와 README_수동.txt가 기준입니다. 기존 배포 ZIP은 덮어쓰지 않습니다.
