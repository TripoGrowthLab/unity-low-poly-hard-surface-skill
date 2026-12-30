# Build a low-poly Unity crate with two LODs

**English** · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

For an AI-generated Unity prop, use Tripo Studio MCP to bake a lighter mesh, then measure the triangles Unity imports. This crate drops from 14,800 to 2,054 triangles while keeping the latch, handle and ground pivot aligned.

| LOD 0 · 14,800 △ | LOD 1 · 2,054 △ |
|:--:|:--:|
| ![Near expedition crate](docs/lod0.jpg) | ![Far expedition crate](docs/lod1.jpg) |

## Run the sample locally

Copy the included Assets/CrateLOD folder into a fresh Built-in Render Pipeline project. After import, choose the menu below and drag the selected prefab into your scene.

`Tools → Field Crate LOD → Build sample`

## What to check

Move the camera back. Check the latch and the feet at the switch. Both renderers should use the same box collider.

**86.1% ↓**　·　IoU **99.241%**　·　0.8633 × 0.7457 × 1.2000 m　·　Tuanjie 1.10.4

Targeting 2,400 triangles gave us **3,338**. We requested 1,500 in a second pass and counted **2,054** after import. Both levels load with base color and tangent-space normals. Look at the orange bumpers. The far mesh rounds the corners and simplifies the latch. Keep the near mesh for close inspections.

The images above are same-camera captures from Tuanjie 1.10.4 (2022.3.62t16), a Unity-compatible editor. Upstream Unity, URP, HDRP, mobile frame time and memory use remain untested. The IoU is for one visible silhouette.

[Measured results](docs/results.md) · [Workflow and troubleshooting](docs/workflow.md) · [Agent instructions](SKILL.md)

## Make a new asset

The example is ready to run offline after setup. To create your own version, use Tripo Studio MCP in a compatible agent. Paste the setup request below only if the service is missing.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Sign in through the browser and verify the tools first. Confirm inputs and the credit estimate before a cloud task. Never put credentials in chat.

[Tripo Studio MCP · Setup guide](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_a_readme_v1) · [AI-generated sample](NOTICE.md) · [JSON](docs/run.json)
