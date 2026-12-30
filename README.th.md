# สร้างกล่องโพลิกอนต่ำแบบสองระดับ LOD ใน Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · **ไทย**

ใช้ Tripo Studio MCP ลดจำนวนโพลิกอนและอบรายละเอียดลงบนพื้นผิว เมื่อนำเข้า Unity จำนวนสามเหลี่ยมลดจาก 14,800 เหลือ 2,054 รูป มือจับและจุดหมุนที่ฐานยังตรงกัน

| LOD 0 · 14,800 △ | LOD 1 · 2,054 △ |
|:--:|:--:|
| ![Near expedition crate](docs/lod0.jpg) | ![Far expedition crate](docs/lod1.jpg) |

## รันตัวอย่างบนเครื่อง

คัดลอก Assets/CrateLOD ไปยังโปรเจกต์ใหม่ที่ใช้ระบบเรนเดอร์ในตัว หลังนำเข้าให้เลือกเมนูด้านล่างแล้วลากพรีแฟบลงในฉาก

`Tools → Field Crate LOD → Build sample`

## สิ่งที่ต้องตรวจสอบ

เลื่อนกล้องออกเพื่อตรวจตัวล็อกและขากล่อง ทั้งสองระดับใช้ Box Collider ร่วมกัน

**86.1% ↓**　·　IoU **99.241%**　·　0.8633 × 0.7457 × 1.2000 m　·　Tuanjie 1.10.4

[ผลการวัด](docs/results.md) · [ขั้นตอนและการแก้ปัญหา](docs/workflow.md) · [คำแนะนำสำหรับเอเจนต์](SKILL.md)

## สร้างโมเดลของคุณเอง

เมื่อติดตั้งเครื่องมือแล้วจะรันตัวอย่างแบบออฟไลน์ได้ หากต้องการสร้างโมเดลใหม่ ให้ใช้ Tripo Studio MCP ในเอเจนต์ที่รองรับ วางคำขอด้านล่างเฉพาะเมื่อยังไม่ได้เชื่อมต่อ

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

เข้าสู่ระบบผ่านเบราว์เซอร์แล้วตรวจสอบรายการเครื่องมือ ยืนยันข้อมูลนำเข้าและจำนวนเครดิตโดยประมาณก่อนเริ่มงานบนคลาวด์ อย่าส่งข้อมูลเข้าสู่ระบบในแชต

[Tripo Studio MCP · วิธีเชื่อมต่อ](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_a_readme_v1) · [ตัวอย่างที่สร้างด้วย AI](NOTICE.md) · [JSON](docs/run.json)
