# Plan: Mock Persistence — BE-Refactor-Friendly

Status: ❌ Rejected (2026-05-24) — user prefers in-memory mock, data resets on Play stop.
Date: 2026-05-24
Feature slug: `mock_persistence`

> **Decision (2026-05-24):** Không persist. Giữ in-memory như hiện tại. Yêu cầu thay thế: mock phải **ổn định** và **dễ swap sang BE thật** (giữ nguyên các nguyên tắc refactor-friendly ở §2 — chỉ bỏ phần file I/O).

---

## 1. Goal / Mục tiêu

EN: Persist per-user mock data (garden plots + inventory) to local disk so state survives between Play sessions, **structured so swapping to a real HTTP backend is a one-line DI change** with zero edits to Application / Domain / Presentation layers.

VN: Lưu data per-user (vườn + kho) xuống đĩa cục bộ, **thiết kế sao cho khi gắn BE thật chỉ cần đổi 1 dòng DI** — không phải sửa Use Case, Manager, View.

---

## 2. Refactor-friendliness principles

Đây là **trọng tâm**. Mọi quyết định kỹ thuật phục vụ 4 nguyên tắc:

| # | Nguyên tắc | Hệ quả |
|---|-----------|--------|
| 1 | **Persistence là chi tiết của service implementation, không leak ra ngoài.** | File I/O nằm **trong** `MockGardenService` / `MockInventoryService`. Use Cases / Managers không biết gì về JSON, đĩa, hay `PlayerPrefs`. |
| 2 | **Interface = wire contract.** Async, DTO-style, idempotent. | `IGardenService` / `IInventoryService` đã async; giữ nguyên signature. Mock giả lập y hệt HTTP (delay, có thể trả lỗi). |
| 3 | **DI swap point ở 1 chỗ duy nhất.** | `GardenManager.SetupDependencies` + `InventoryManager.SetupDependencies` là nơi duy nhất `new MockXxxService()`. Khi BE sẵn sàng → đổi sang `new HttpGardenService(baseUrl)`. |
| 4 | **Domain entities = wire shape.** | Không thêm field local-only (như `_dirty`, `_lastSavedAt`) vào `Plot` / `PlantedFlower` / `InventoryItem`. Metadata save/load nằm trong storage wrapper. |

---

## 3. Architecture

```
┌─────────────────────────────────────────────────────────────┐
│  Application Layer (Managers, Use Cases)                    │
│  ↓ chỉ biết IGardenService / IInventoryService              │
└─────────────────────────────────────────────────────────────┘
                          │
        ┌─────────────────┴─────────────────┐
        │                                   │
┌───────▼────────────┐            ┌─────────▼──────────────┐
│ MockGardenService  │            │ HttpGardenService      │
│ (current + persist)│            │ (future, drop-in)      │
│                    │            │                        │
│ uses ↓             │            │ uses ↓                 │
│ ILocalStore        │            │ HttpClient + JsonSer.. │
└───────┬────────────┘            └────────────────────────┘
        │
┌───────▼────────────┐
│ FileLocalStore     │   ← duy nhất implementation hiện tại
│ (JsonUtility +     │
│  persistentDataPath)│
└────────────────────┘
```

**Key abstraction:** `ILocalStore` — tiny interface mock service dùng để load/save. Khi swap sang HTTP service, store này bị xoá khỏi đường truyền tự nhiên (HttpService không cần local store; nó gọi REST).

---

## 4. New types

### 4.1 `ILocalStore` (Infrastructure, private to mock services)

```csharp
namespace EcoGame.Shared.Infrastructure.Persistence
{
    public interface ILocalStore
    {
        bool Exists(string key);
        T Load<T>(string key) where T : class;
        void Save<T>(string key, T data);
        void Delete(string key);
    }
}
```

### 4.2 `FileLocalStore` (default impl)

- Path: `Application.persistentDataPath/mock/{key}.json`
- Uses `JsonUtility` (đủ cho Domain entities — đều `[Serializable]`).
- Thread-safe writes via lock (mock services có thể được gọi parallel từ batch sync).

### 4.3 Snapshot DTOs (wrappers — không phải thay đổi Domain)

```csharp
[Serializable]
internal class GardenSnapshot
{
    public string UserId;
    public List<Plot> Plots;
    public string SchemaVersion = "1.0";
}

[Serializable]
internal class InventorySnapshot
{
    public string UserId;
    public UserInventory Inventory;
    public string SchemaVersion = "1.0";
}
```

**Tại sao có wrapper?** Để versioning + thêm metadata mà không động vào Domain entities. Khi BE thật trả về cùng shape, wrapper bị bypass (HttpService deserialize trực tiếp về `List<Plot>` / `UserInventory`).

---

## 5. Files to touch

| File | Action | Lý do |
|------|--------|-------|
| `Assets/_Project/Scripts/Modules/Shared/Infrastructure/Persistence/ILocalStore.cs` | **New** | Interface tiny cho file I/O. |
| `Assets/_Project/Scripts/Modules/Shared/Infrastructure/Persistence/FileLocalStore.cs` | **New** | Default impl dùng JsonUtility. |
| `Assets/_Project/Scripts/Modules/Garden/Infrastructure/Services_MockData/MockGardenService.cs` | Edit | Inject `ILocalStore` qua constructor; load trong `GetGardenStateAsync`; save sau mỗi mutation. |
| `Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Services/MockInventoryService.cs` | Edit | Tương tự cho inventory. |
| `Assets/_Project/Scripts/Modules/Garden/Application/Managers/GardenManager.cs` | Edit (1 dòng) | `new MockGardenService(new FileLocalStore())`. |
| `Assets/_Project/Scripts/Modules/Inventory/Application/Managers/InventoryManager.cs` | Edit (1 dòng) | `new MockInventoryService(new FileLocalStore())`. |

**Không đụng:** Domain entities, Use Cases, Presenters, Views, interfaces `IGardenService` / `IInventoryService`, UXML/USS.

---

## 6. Save/Load lifecycle

### 6.1 Garden

| Trigger | Action |
|---------|--------|
| `GetGardenStateAsync(userId)` lần đầu | Nếu file tồn tại → load; nếu không → seed default plots + save. |
| `SyncBatchActionsAsync` thành công | Apply mutations vào in-memory list → save snapshot. |
| `SavePlotStateAsync` | Cập nhật plot → save. |

### 6.2 Inventory

| Trigger | Action |
|---------|--------|
| `GetInventoryAsync(userId)` lần đầu | Nếu file tồn tại → load; nếu không → seed default inventory (4 entries hiện tại) + save. |
| `UseItemAsync` thành công | Decrement → save. |

### 6.3 Key naming
- `garden/{userId}.json`
- `inventory/{userId}.json`

---

## 7. Refactor path khi BE thật sẵn sàng

Khi user muốn cắm BE thật, chỉ làm 3 bước:

1. **Tạo class mới** `HttpGardenService : IGardenService` (gọi REST endpoints, dùng `UnityWebRequest` hoặc `HttpClient`).
2. **Đổi 1 dòng** trong `GardenManager.SetupDependencies`:
   ```csharp
   // FROM:
   _gardenService = new MockGardenService(new FileLocalStore());
   // TO:
   _gardenService = new HttpGardenService(_apiBaseUrl, _authToken);
   ```
3. Lặp lại cho `InventoryManager`.

**Không phải sửa:** Use Cases, Managers (ngoài 1 dòng), Domain, Presenters, Views, UI. Vì interface không đổi và Domain shape đã là wire shape.

**Khi đó `FileLocalStore` thành dead code an toàn để xoá** (hoặc giữ làm offline cache layer nếu muốn — nhưng đó là feature mới, ngoài scope plan này).

---

## 8. Open questions

1. **User ID hiện cứng `user_default`** — giữ vậy cho mock? Khi có auth thật mới đổi? → Reco: giữ.
2. **Schema migration** — nếu tôi đổi `Plot` shape sau này → load file cũ sẽ lỗi. Recommend: bỏ qua handling phức tạp; chỉ check `SchemaVersion`, nếu mismatch → xoá file và seed lại (log warning). OK?
3. **Có cần "reset save" button trong dev** không? Hữu ích để test seed mặc định. → Reco: thêm method `ClearUserData(userId)` trong service, expose qua menu item `EcoGame/Debug/Reset Mock Data`.
4. **Save async hay sync?** JsonUtility là sync. Recommend: sync (file nhỏ <10KB, không lag). OK?

---

## 9. Tradeoffs

| Choice | Pro | Con |
|--------|-----|-----|
| `JsonUtility` (chosen) | Built-in, nhanh, work với `[Serializable]` Domain entities | Không support polymorphism (vd: subclass), không support `Dictionary` |
| `Newtonsoft.Json` | Mạnh, polymorphism OK | Phải import package, lớn hơn |
| `PlayerPrefs` | Đơn giản nhất | Chỉ string/int, hack-y với JSON dài, không debug được |

Domain hiện tại không dùng polymorphism trong save shape (Plot, PlantedFlower, InventoryItem đều flat) → JsonUtility OK.

---

## 10. Risks

- **MEDIUM**: `JsonUtility` không support `DateTime` mặc định tốt trên một số version — nó serialize OK nhưng có thể mất millisecond precision. Mitigation: nếu thấy bug → wrap `DateTime` thành `long ticks` trong DTO.
- **MEDIUM**: Mock service hiện có thể đang seed inventory trong ctor — phải đảm bảo seed CHỈ chạy khi file chưa tồn tại, không override save mỗi lần boot. Mitigation: kiểm tra `_store.Exists(key)` trước seed.
- **LOW**: `persistentDataPath` khác nhau giữa Editor / Build. Mitigation: log path khi load lần đầu để dễ debug.
- **LOW**: Concurrent save từ 2 actions overlapping → race. Mitigation: lock trong `FileLocalStore.Save`.

---

## 11. Implementation order (khi user `cook`)

1. Tạo `ILocalStore.cs` + `FileLocalStore.cs` (Shared module).
2. Refactor `MockGardenService` — accept `ILocalStore` qua ctor, hook load/save.
3. Refactor `MockInventoryService` — tương tự.
4. Đổi `GardenManager.SetupDependencies` + `InventoryManager.SetupDependencies` (1 dòng mỗi nơi).
5. Thêm menu `EcoGame/Debug/Reset Mock Data` (Editor-only script).
6. Smoke test: trồng hoa → Stop Play → Play lại → hoa vẫn còn.
7. Bilingual implementation guide `docs/mock_persistence/implementation_guide.md`.

---

## 12. Acceptance criteria

- [ ] Trồng 1 hoa, tưới vài lần → Stop Play → Play lại: hoa và XP vẫn nguyên.
- [ ] Inventory sau khi tiêu thụ 1 hạt → Stop Play → Play lại: quantity giữ giá trị đã trừ.
- [ ] Menu `EcoGame/Debug/Reset Mock Data` xoá được file và seed lại default.
- [ ] Console không có lỗi đỏ.
- [ ] `IGardenService` / `IInventoryService` interface KHÔNG đổi.
- [ ] Use Cases / Managers / Views KHÔNG đổi (ngoài 1 dòng DI).
- [ ] Khi giả lập swap BE: viết 1 class `FakeHttpGardenService : IGardenService` (return hardcoded data) và đổi 1 dòng DI → build vẫn run.

---

**→ Chờ user `cook` để bắt đầu implement.**
