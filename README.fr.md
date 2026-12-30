# Créer une caisse légère avec deux niveaux de détail dans Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · **Français** · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Réduisez le maillage avec Tripo Studio MCP et transférez les détails. Unity compte 2 054 triangles au lieu de 14 800. La poignée et le pivot au sol restent alignés.

| LOD 0 · 14,800 △ | LOD 1 · 2,054 △ |
|:--:|:--:|
| ![Near expedition crate](docs/lod0.jpg) | ![Far expedition crate](docs/lod1.jpg) |

## Lancer l’exemple en local

Copiez Assets/CrateLOD dans un projet neuf utilisant le rendu intégré. Après l’import, choisissez la commande ci-dessous et faites glisser le prefab dans la scène.

`Tools → Field Crate LOD → Build sample`

## Points à vérifier

Reculez la caméra et observez le loquet et les pieds. Les deux niveaux partagent le même Box Collider.

**86.1% ↓**　·　IoU **99.241%**　·　0.8633 × 0.7457 × 1.2000 m　·　Tuanjie 1.10.4

[Résultats mesurés](docs/results.md) · [Procédure et dépannage](docs/workflow.md) · [Consignes pour l’agent](SKILL.md)

## Créer votre propre modèle

Une fois les outils installés, l’exemple fonctionne hors ligne. Pour créer un modèle, utilisez Tripo Studio MCP dans un agent compatible. Copiez la demande ci-dessous uniquement si la connexion manque.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Connectez-vous dans le navigateur et vérifiez les outils. Confirmez les entrées et le coût estimé en crédits avant de lancer une tâche en ligne. Ne partagez jamais vos identifiants dans la conversation.

[Tripo Studio MCP · Guide de connexion](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_a_readme_v1) · [Exemple généré par IA](NOTICE.md) · [JSON](docs/run.json)
