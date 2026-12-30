# Peti berpoligon rendah dengan dua LOD di Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · **Bahasa Indonesia** · [ไทย](README.th.md)

Sederhanakan mesh dengan Tripo Studio MCP dan panggang detail teksturnya. Di Unity jumlah segitiga turun dari 14.800 menjadi 2.054. Pegangan dan titik tumpu tetap sejajar.

| LOD 0 · 14,800 △ | LOD 1 · 2,054 △ |
|:--:|:--:|
| ![Near expedition crate](docs/lod0.jpg) | ![Far expedition crate](docs/lod1.jpg) |

## Jalankan contoh di komputer

Salin Assets/CrateLOD ke proyek baru dengan pipeline render bawaan. Setelah impor, pilih perintah berikut lalu seret prefab ke adegan.

`Tools → Field Crate LOD → Build sample`

## Hal yang perlu diperiksa

Jauhkan kamera dan perhatikan pengunci serta kaki peti. Kedua tingkat memakai satu Box Collider.

**86.1% ↓**　·　IoU **99.241%**　·　0.8633 × 0.7457 × 1.2000 m　·　Tuanjie 1.10.4

[Hasil pengukuran](docs/results.md) · [Panduan dan pemecahan masalah](docs/workflow.md) · [Petunjuk untuk agen](SKILL.md)

## Buat model sendiri

Setelah dependensi terpasang, contoh dapat dijalankan secara luring. Untuk membuat model baru, gunakan Tripo Studio MCP di agen yang kompatibel. Tempel permintaan berikut hanya jika belum terhubung.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Masuk melalui peramban dan periksa daftar alat. Konfirmasikan masukan dan perkiraan kredit sebelum memulai tugas cloud. Jangan bagikan informasi masuk di obrolan.

[Tripo Studio MCP · Panduan koneksi](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_a_readme_v1) · [Contoh buatan AI](NOTICE.md) · [JSON](docs/run.json)
