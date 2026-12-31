# Import measurements · expedition crate

**English** · [简体中文](results.zh.md)

**Which LOD fits a 2,400-triangle budget?** Use the exported count. The 2,400 request returned 3,338 triangles. The 1,500 request returned 2,054 and left 346 triangles to spare.

Start with the [near](lod0.jpg) and [far](lod1.jpg) views. If the feet jump when the camera pulls back, check the base height and pivot before making another mesh. If only the latch softens, try moving the transition farther away. The single-view score below cannot tell you when that change becomes noticeable in play.

## Import and silhouette checks

Tuanjie 1.10.4 (2022.3.62t16) on macOS, Built-in pipeline, 31 December 2026 UTC+8. The editor reloaded the saved prefab. [Settings and UTC timestamps](run.json) · [reproduction](workflow.md).

| Source | Requested triangles | Measured | Decision |
| --- | ---: | ---: | --- |
| HD v3.5 | 18,000 | 14,800 | Near |
| P2 from original | 2,400 | 3,338 | Exceeds 2,400 cap, GLB checked before import |
| P2 from original | 1,500 | 2,054 | Far |

- Imported reduction of 86.12%. Near dimensions X × Y × Z in metres were 0.8633 × 0.7457 × 1.2000.
- Camera at 20° elevation and 60° yaw. The 900 × 780 mask intersection over union was **99.241%**. The code forces each LOD, hides the floor and thresholds alpha at 128. Pass threshold is 95%.
- Color and normal textures stayed assigned on both renderers after reloading. A shared BoxCollider uses the near bounds. The editor checks ground height within 0.5% of the longest side, centre drift under 1.2%, and the length of the size-difference vector under 2.5%.
- Negative control passed. Lifting the far mesh by one near-mesh height was rejected. 
- The local build runs without a Tripo account. For the reference run, the published cost components at test time estimate 35 HD + 10 standard texture + 5 PBR + 2 × 35 for the two P2 triangle reductions, approximately 120 credits before other charges or quotas. This is an estimate. Actual per-task debits were unavailable in the MCP result.

```text
PAIR PASS CrateLOD near=14800 far=2054 maps=ok lifted=rejected size=(0.8633, 0.7457, 1.2000)
CrateLOD silhouette=0.99241 pixels=325118/327606
```

Look at the orange bumpers. The far mesh rounds the corners and simplifies the latch. Keep the near mesh for close inspections. Only the captured view was scored. This is a geometry and pairing test, with no draw-call or FPS claim.
