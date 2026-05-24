# Plan: Plant EXP Bar (World-Space)

Status: 🟡 Draft — awaiting `cook`
Date: 2026-05-24
Feature slug: `plant_exp_bar`

---

## 1. Goal / Mục tiêu

EN: Show a per-plant EXP progress bar and current level above each planted flower so the player can see how close it is to leveling up.

VN: Hiển thị thanh EXP và level hiện tại ngay phía trên mỗi cây để người chơi quan sát khi nào cây sẽ lên stage mới.

---

## 2. Scope

**In scope:**
- World-space UI (Canvas con của plant prefab) gồm: fill bar + label `Lv.{stage}` + tooltip `xp / nextXp`.
- Auto-update khi `GardenManager.OnGardenStateUpdated` fire (planting + care actions tăng XP).
- Hide bar khi cây đạt max stage.
- Billboard: bar luôn quay về camera (2D ortho → không xoay; nhưng vẫn fix scale theo zoom).

**Out of scope:**
- Floating "+XP" popup khi vừa tưới/bón (có thể làm sau).
- Level-up VFX/particle.
- Tween animation cho fill bar (lần này set value trực tiếp).
- Screen-space-overlay HUD tooltip.

---

## 3. Files to touch

| File | Action | Lý do |
|------|--------|-------|
| `Assets/_Project/Scripts/Modules/Garden/Domain/Entities/FlowerTemplate.cs` | Edit | Thêm helper `GetXpForStage(int stage)` và `MaxStage` property dùng `Stages` list. |
| `Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlantExpBarView.cs` | **New** | Component gắn lên Canvas con của plant prefab. Nhận `PlantedFlower` + `FlowerTemplate` → set fill / label. |
| `Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlantView.cs` | Edit | Thêm tham chiếu `PlantExpBarView` + gọi `bar.Refresh(state, template)` trong `UpdateVisuals`. |
| `Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlotView.cs` | Edit | Sau khi instantiate plant prefab, lấy `PlantView` con và truyền cả `PlantedFlower` lẫn `FlowerTemplate` xuống. |
| Plant prefab (vd: `Plant_Sunflower.prefab`, `Plant_Rose.prefab`) | Edit (Unity Editor) | Thêm child Canvas + Slider/Image fill + Label `Lv.X`. Gán `PlantExpBarView` vào root canvas. |

---

## 4. Approach (technical)

### 4.1 Data flow

```
SyncActions → server returns updated Plot list
  → GardenManager.UpdateLocalState(updated)
    → OnGardenStateUpdated.Invoke(plots)
      → GardenPresenter.HandleGardenStateUpdated
        → foreach plot → PlotView.Refresh(plot)
          → PlantView.UpdateVisuals(state, prefab, template)  ← NEW: pass template
            → PlantExpBarView.Refresh(state, template)        ← NEW
```

### 4.2 `PlantExpBarView` API

```csharp
public class PlantExpBarView : MonoBehaviour
{
    [SerializeField] private Image _fill;        // type=Filled, horizontal
    [SerializeField] private TMP_Text _levelLabel;
    [SerializeField] private TMP_Text _xpLabel;  // optional "12 / 50"
    [SerializeField] private GameObject _maxBadge; // optional "MAX"

    public void Refresh(PlantedFlower state, FlowerTemplate template)
    {
        // 1. Find next stage threshold from template.Stages
        // 2. If current stage >= MaxStage → show MAX badge, hide bar
        // 3. Else fill = (CurrentXp - prevStageXp) / (nextStageXp - prevStageXp)
        // 4. Update labels
    }
}
```

### 4.3 `FlowerTemplate.GetXpForStage`

```csharp
public int GetXpRequiredForStage(int stage)
    => Stages?.Find(s => s.Level == stage)?.XpRequired ?? 0;

public int MaxStage
    => Stages != null && Stages.Count > 0 ? Stages[Stages.Count - 1].Level : 1;
```

### 4.4 Unity Editor wiring

Plant prefab cần thêm child:
```
Plant_Sunflower (root, Sprite Renderer)
└── ExpBar (Canvas, RenderMode=World Space, scale 0.01)
    ├── Background (Image, dark pill)
    │   └── Fill (Image, type=Filled, light green)
    ├── LevelLabel (TMP, "Lv.1")
    └── XpLabel (TMP, "0 / 50", small)
```

`PlantExpBarView` gắn lên ExpBar Canvas, drag 3 ref vào fields.

---

## 5. Open questions / quyết định cần xác nhận

1. **TextMeshPro vs UI.Text** — recommend TMP (đã thường dùng). OK?
2. **Bar position** — phía trên hoa (offset Y dương) hay dưới? Recommend trên.
3. **MAX stage** — hiện badge "MAX" rồi vẫn show level Lv.{max}, hay hide hẳn bar? Recommend show "MAX" badge thay bar.
4. **Max stage XP** — `Stages` cuối có cần `XpRequired`? Hiện chưa rõ data; sẽ treat stage cuối là max.

---

## 6. Tradeoffs

| Option | Pro | Con |
|--------|-----|-----|
| **World-space Canvas trên prefab (chosen)** | Bám sát cây, không cần lookup screen→world mỗi frame, đơn giản | Có thể bị sprite khác đè; cần fix render order |
| Screen-space HUD tooltip on click | Không bị occlude; nhiều chỗ hơn để hiển thị info | Phải click mới thấy → kém trực quan, user phải tự kiểm tra |
| Overlay Canvas + WorldToScreen update | Sắc nét vì pixel-perfect | Phải update vị trí mỗi frame; phức tạp khi nhiều cây |

---

## 7. Risks

- **MEDIUM**: Sorting order — bar nằm trong Canvas world-space có thể bị plant sprite đè. Mitigation: set Canvas sorting layer cao hơn hoặc dùng `Sorting Group`.
- **LOW**: TMP package có thể chưa import. Mitigation: dùng UI.Text fallback nếu cần.
- **LOW**: `FlowerTemplate.Stages` chưa có data trong mock service. Mitigation: bar hide gracefully khi `Stages` rỗng (no-op refresh).

---

## 8. Implementation order (khi user `cook`)

1. Edit `FlowerTemplate.cs` — thêm helpers.
2. Create `PlantExpBarView.cs`.
3. Edit `PlantView.cs` — accept template + delegate to bar.
4. Edit `PlotView.cs` — fetch template from `GardenManager.GetFlowerTemplate` và truyền xuống PlantView.
5. Verify mock service `Stages` data có giá trị (nếu không → seed mock data).
6. Hướng dẫn user setup prefab trong Unity Editor.

---

## 9. Acceptance criteria

- [ ] Plant prefab có ExpBar visible trong Play Mode khi cây vừa được trồng (Lv.1, 0/X).
- [ ] Tưới nước → fill bar tăng + label `xp/next` update.
- [ ] Khi đủ XP → stage++, bar reset về 0 và label thành `Lv.{n+1}`.
- [ ] Khi đạt max stage → hiện badge MAX, bar ẩn.
- [ ] Không có lỗi đỏ Console.

---

**→ Chờ user ra lệnh `cook` để bắt đầu implement.**
