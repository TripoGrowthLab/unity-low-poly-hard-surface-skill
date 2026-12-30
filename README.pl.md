# Skrzynia z dwoma poziomami LOD w Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · **Polski** · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Uprość siatkę za pomocą Tripo Studio MCP i wypal detale. Unity zlicza 2 054 zamiast 14 800 trójkątów. Uchwyt i punkt podstawy pozostają na miejscu.

| LOD 0 · 14,800 △ | LOD 1 · 2,054 △ |
|:--:|:--:|
| ![Near expedition crate](docs/lod0.jpg) | ![Far expedition crate](docs/lod1.jpg) |

## Uruchom przykład lokalnie

Skopiuj Assets/CrateLOD do nowego projektu z wbudowanym potokiem renderowania. Po imporcie wybierz poniższe polecenie i przeciągnij prefabrykat na scenę.

`Tools → Field Crate LOD → Build sample`

## Co sprawdzić

Oddal kamerę i sprawdź zatrzask oraz nóżki. Oba poziomy mają wspólny Box Collider.

**86.1% ↓**　·　IoU **99.241%**　·　0.8633 × 0.7457 × 1.2000 m　·　Tuanjie 1.10.4

[Wyniki pomiarów](docs/results.md) · [Instrukcje i rozwiązywanie problemów](docs/workflow.md) · [Instrukcje dla agenta](SKILL.md)

## Utwórz własny model

Po zainstalowaniu zależności przykład działa bez internetu. Aby utworzyć nowy model, użyj Tripo Studio MCP w zgodnym agencie. Wklej poniższe polecenie tylko wtedy, gdy nie masz jeszcze połączenia.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Zaloguj się w przeglądarce i sprawdź listę narzędzi. Przed zadaniem w chmurze potwierdź dane wejściowe i szacowany koszt w kredytach. Nie podawaj danych logowania na czacie.

[Tripo Studio MCP · Konfiguracja](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_a_readme_v1) · [Przykład wygenerowany przez AI](NOTICE.md) · [JSON](docs/run.json)
