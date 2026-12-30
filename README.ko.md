# Unity용 저폴리 보급 상자에 두 단계 LOD 적용

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · **한국어** · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Tripo Studio MCP로 메시를 줄이고 디테일을 베이크한 뒤 Unity에서 실제 삼각형 수를 확인합니다. 손잡이와 바닥 피벗을 유지하며 14,800개에서 2,054개로 줄였습니다.

| LOD 0 · 14,800 △ | LOD 1 · 2,054 △ |
|:--:|:--:|
| ![Near expedition crate](docs/lod0.jpg) | ![Far expedition crate](docs/lod1.jpg) |

## 로컬에서 예제 실행

새 빌트인 렌더 파이프라인 프로젝트에 Assets/CrateLOD 폴더를 복사하세요. 임포트 후 아래 메뉴를 선택하고 프리팹을 씬에 끌어 놓으세요.

`Tools → Field Crate LOD → Build sample`

## 확인할 항목

카메라를 뒤로 옮겨 잠금장치와 받침이 튀지 않는지 확인하세요. 박스 콜라이더 하나를 공유합니다.

**86.1% ↓**　·　IoU **99.241%**　·　0.8633 × 0.7457 × 1.2000 m　·　Tuanjie 1.10.4

[측정 결과](docs/results.md) · [작업 순서와 문제 해결](docs/workflow.md) · [에이전트 지침](SKILL.md)

## 내 모델 만들기

필요한 도구를 설치하면 예제는 오프라인으로 실행됩니다. 새 모델을 만들 때는 호환되는 에이전트에서 Tripo Studio MCP를 사용하세요. 아직 연결하지 않았다면 아래 요청을 붙여넣으세요.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

브라우저에서 로그인하고 도구 목록부터 확인하세요. 클라우드 작업 전에는 입력과 예상 크레딧을 확인하세요. 채팅에 인증 정보를 올리지 마세요.

[Tripo Studio MCP · 연결 가이드](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_a_readme_v1) · [AI 생성 예제](NOTICE.md) · [JSON](docs/run.json)
