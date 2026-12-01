# Re:메타모르포제 캔디나 한국어 패치

[Re:メタモルフォーゼ・キャンディーナ](https://store.steampowered.com/app/4804430/)의 비공식 한국어 팬 패치입니다.

현재 버전: **v1.0.0 배포 후보** / 지원: Windows Steam판 빌드 **24063015**, AppID 4804430.

## 배포본

v1.0.0은 공개 전 배포 후보입니다. 배포 파일은 [Releases](https://github.com/etashi04/Re-Metamorphosis-Candina/releases)에서 제공할 예정이며, 자동판과 수동판은 같은 번역을 포함합니다.

## 자동 설치

0. 게임을 종료하고 필요한 세이브를 백업합니다. 수동판이나 이전 시험본이 적용되어 있다면 먼저 원본을 복원합니다.
1. 자동 설치 ZIP을 게임 폴더 밖에 모두 압축 해제합니다.
2. 'Re메타모르포제 캔디나 한국어 패치 v1.0.0.exe'를 실행합니다.
3. ReMetacan_02.exe가 있는 게임 폴더를 선택하고 검사 → 한국어 패치 설치를 누릅니다.
4. Steam에서 게임을 실행하고 언어 선택에서 한국어를 선택합니다.

## 수동 설치

0. 게임을 종료합니다. 이전 패치가 있으면 해당 패치의 방법으로 원본을 먼저 복원합니다.
1. 수동 설치 ZIP을 모두 압축 해제합니다.
2. 게임 폴더 밖에 ReMetacan_02_Data의 level0, sharedassets0.assets, resources.assets 원본 3개와 필요한 세이브를 백업합니다.
3. '패치파일' 폴더 안의 모든 파일·폴더를 ReMetacan_02.exe가 있는 게임 폴더에 붙여넣고 덮어씁니다. '패치파일' 폴더 자체를 넣지 않습니다.
4. Steam에서 게임을 실행하고 언어 선택에서 한국어를 선택합니다.

## 복구

- 자동판: 게임을 종료한 뒤 같은 설치기에서 게임 폴더를 검사하고 ‘원본으로 돌아가기’를 누릅니다. 게임 폴더의 _ReMetacan_KR_Backup_v1.0.0은 복구에 필요하므로 삭제·수정하지 마세요. 파일이나 백업이 변경되면 복구를 중단합니다. 원본 백업이 손상되었을 때는 Steam 파일 무결성 검사로 원본을 복원하고 ReMetacan_KoreanPatch_Licenses 폴더를 제거합니다. 세이브는 삭제하지 않습니다.
- 수동판: 게임을 종료하고 따로 백업한 level0, sharedassets0.assets, resources.assets를 ReMetacan_02_Data에 되돌린 뒤 ReMetacan_KoreanPatch_Licenses 폴더를 삭제합니다. 원본 백업이 없으면 Steam 파일 무결성 검사로 원본을 복원하고 같은 라이선스 폴더를 제거합니다. 세이브는 삭제하지 않습니다. 수동판은 자동 설치기의 복구 기록을 만들지 않으므로 자동판의 복구 버튼으로 복원할 수 없습니다.

## 오류 해결

- 이 설치기는 디지털 서명이 없어 Windows 스마트 앱 컨트롤에서 차단될 수 있습니다. 설치 EXE만 차단된다면 수동판을 사용할 수 있습니다.
- 스마트 앱 컨트롤이 실제 차단 원인일 때 사용자가 판단하여 Windows 보안 → 앱 및 브라우저 컨트롤 → 스마트 앱 컨트롤 설정에서 끌 수 있습니다. PC 전체의 앱 보호 수준이 낮아지므로 변경 전 재활성화 안내를 확인하세요. 설치기는 보안 설정을 변경하지 않습니다.
- 공식 안내: https://support.microsoft.com/en-gb/windows/security/threat-malware-protection/smart-app-control-frequently-asked-questions
- 경로가 너무 길다는 오류가 나오면 게임을 더 짧은 경로의 Steam 라이브러리로 이동하세요.

## 주의

- 원작자·개발사·배급사와 무관한 비공식 한국어 팬 패치입니다.
- 게임 업데이트 후 호환되지 않을 수 있습니다.
- 배포 파일은 SHA256SUMS.txt로 무결성을 확인할 수 있습니다.
- 전체 분기 플레이 및 모든 배율의 화면 검증을 완료하지 않은 배포 후보입니다. 일부 배경·문서 이미지의 원문이 남아 있습니다.
- 제작진의 고유명사, 출처 표기와 URL은 원문을 유지합니다.
- Steam 업데이트 후에는 바로 덮어쓰지 말고 지원 빌드를 확인하세요.
- 세이브는 %USERPROFILE%\AppData\LocalLow\DefaultCompany\ReMetacan_02\Utage\SaveReMetaCan_02에 있습니다. 패치는 해당 폴더를 변경하지 않습니다.
- 원본 3개 파일과 추가 라이선스 파일 이외 게임 파일을 바꾸지 마세요.
- 글꼴 Galmuri의 저작권 및 SIL Open Font License는 제3자_라이선스_고지.txt를 확인하세요.
