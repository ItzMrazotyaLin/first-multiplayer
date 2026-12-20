# VIP Order System — Modified Scripts & Scene Setup Guide

## Behavior summary

- Each active delivery order is wrapped in `DeliveryManager.DeliveryOrder`
  (`recipeSO`, `isVip`, `vipTimeRemaining`, `vipDuration`).
- On spawn, an order rolls `vipOrderChance` (default **25%**) to become VIP. A VIP order
  starts with `vipTimeRemaining = vipDuration` (default **30s**).
- While the game is playing, `DeliveryManager.Update()` counts down the VIP timer.
  When it reaches 0 the bonus expires (`isVip = false`) and the order pays the standard price.
- Delivering an order while `isVip` is still true pays **`recipeSO.price * 2`**; otherwise `recipeSO.price`.
  The final amount is passed as `payout` (with `isVip`) through `OnRecipeSuccess` event args.
- The order card (`DeliveryManagerSingleUI`) shows a VIP badge + gold/amber highlight,
  a countdown (`"24s"` text and/or a filled bar) and the **2x price** while VIP, and
  automatically reverts to the normal look/price when the timer expires.

## Modified / created scripts

| Script | Status | Changes |
|---|---|---|
| `Assets/Scripts/Managers/DeliveryManager.cs` | **Modified** | Added nested `DeliveryOrder` wrapper (`recipeSO`, `isVip`, `vipTimeRemaining`, `vipDuration`); `[SerializeField] vipOrderChance = 0.25f` and `vipDuration = 30f`; VIP roll on spawn; VIP countdown + expiry in `Update()`; `OnRecipeSuccessEventArgs` now also carries `isVip` and `payout` (the old `recipeSO` field is untouched); new `GetWaitingOrderList()`; `GetWaitingRecipeSOList()` kept for backward compatibility. |
| `Assets/Scripts/Managers/MoneyManager.cs` | **Modified** | Awards `e.payout` (price × 2 for live-VIP deliveries) instead of always `e.recipeSO.price`; falls back to `e.recipeSO.price` if no payout is set. Existing `OnDestroy` unsubscription kept. |
| `Assets/Scripts/UI/DeliveryManagerSingleUI.cs` | **Modified** | VIP badge, gold background/name highlight, VIP countdown text and/or fill bar, 2x price display, automatic visual revert on VIP expiry. Countdown text is rewritten **only when `Mathf.CeilToInt` changes** → steady-state `Update()` is 0 B garbage/frame. `SetRecipeSO(RecipeSO)` kept for backward compatibility; new `SetOrder(DeliveryOrder)`. |
| `Assets/Scripts/UI/DeliveryManagerUI.cs` | **Modified** | Passes full `DeliveryOrder` to each card via `SetOrder(...)`; added `OnDestroy` with clean event unsubscriptions. |
| `Assets/Scripts/Managers/SoundManager.cs` | **Modified** | Added `OnDestroy` with clean unsubscriptions for all events it listens to. No behavior change. |

No new scripts were created. `RecipeSO`, `RecipeListSO`, `MoneyUI`, `SoundManager` gameplay
behavior and all existing `RecipeSO` assets are fully backward compatible — no asset changes required.

---

## Step-by-step: add VIP visuals to `RecipeTemplate`

`RecipeTemplate` lives in **`GameScene` → Canvas → DeliveryManagerUI → ContainerTemplate → RecipeTemplate**
(the template object that already carries the `DeliveryManagerSingleUI` component; its existing children
are `Background`, `RecipeText`, `RecipeCost`, `BurgerName`, `BurgerRecipeIcons`).
If you later turn it into a prefab, apply the same steps on the prefab.

All new fields are **optional** — the scene runs fine before wiring them (VIP orders then show the
2x price and, if `Background` is wired, the gold tint). Follow the steps to get the full look:

### 1. VIP badge (label)

1. Right-click `RecipeTemplate` → **Create Empty**, name it `VipBadge`.
2. RectTransform: anchors **top-right** (`Anchor Min (1, 1)`, `Anchor Max (1, 1)`), `Pivot (1, 1)`,
   `Anchored Position (0, 0)`, `Size Delta (48, 24)`.
3. **Add Component → UI → Image**: `Color` = gold, e.g. RGBA `(255, 215, 0, 255)` (or any amber tone).
4. Right-click `VipBadge` → **UI → Text - TextMeshPro** (name it `VipLabel`):
   - `Text` = `VIP`, `Font Size` ≈ 16, **Bold**, alignment **Center**, `Color` = near-black e.g. `(30, 20, 0, 255)`.
   - RectTransform: stretch to fill the badge (`Anchor Min (0, 0)`, `Anchor Max (1, 1)`, deltas `0`).

### 2. VIP timer — countdown text (option A) and/or fill bar (option B)

**Option A — `VipTimerText`** (shows `30s → 1s`):

1. Right-click `RecipeTemplate` → **UI → Text - TextMeshPro**, name it `VipTimerText`.
2. RectTransform: anchors **bottom-right** (`Anchor Min (1, 0)`, `Anchor Max (1, 0)`), `Pivot (1, 0)`,
   `Anchored Position (0, 2)`, `Size Delta (48, 20)`.
3. `Font Size` ≈ 14, alignment **Center**, `Color` = gold or white. The script drives the text.

**Option B — `VipTimerBar`** (horizontal fill bar draining over 30 s):

1. Right-click `RecipeTemplate` → **UI → Image**, name it `VipTimerBar`.
2. RectTransform: anchors **stretch bottom** (`Anchor Min (0, 0)`, `Anchor Max (1, 0)`), `Pivot (0.5, 0)`,
   `Anchored Position (0, 0)`, `Size Delta (0, 6)` (a 6 px strip along the card bottom).
3. `Image Type` = **Filled**, `Fill Method` = **Horizontal**, `Fill Origin` = **Left**,
   `Color` = gold/green, e.g. `(255, 200, 0, 255)`.

You can add **both** — the script shows whichever is assigned.

### 3. Wire the `DeliveryManagerSingleUI` component (on `RecipeTemplate`)

| Inspector field | Drag this object |
|---|---|
| `Background Image` | `RecipeTemplate/Background` |
| `Vip Badge` | `RecipeTemplate/VipBadge` |
| `Vip Timer Text` | `RecipeTemplate/VipTimerText` (if added) |
| `Vip Timer Bar` | `RecipeTemplate/VipTimerBar` (if added) |

Then adjust (optional):
- `Vip Background Color` — tint of `Background` while VIP (default gold `255, 215, 0, 255`).
- `Vip Name Color` — used by the fallback highlight only (when neither `Vip Badge` nor
  `Background Image` is assigned, the recipe name is tinted instead).

### 4. Tune the `DeliveryManager` component (GameScene → `DeliveryManager` object)

New fields under **VIP Orders**:

| Field | Meaning | Default |
|---|---|---|
| `Vip Order Chance` | Probability (0–1) that a spawned order is VIP | `0.25` |
| `Vip Duration` | Seconds the VIP bonus lasts | `30` |

No other scene changes are needed: `MoneyManager`, `MoneyUI`, `SoundManager` and all
`RecipeSO` assets keep working unchanged.

---

## Event compatibility notes

- `OnRecipeSuccessEventArgs` still has `recipeSO`; `isVip` and `payout` were added alongside it,
  so any existing subscriber compiles and behaves as before.
- `OnRecipeSpawned`, `OnRecipeCompleted`, `OnDeliverySuccess`, `OnDeliveryFailed` are unchanged
  (`SoundManager`, `DeliveryManagerUI`, `MoneyUI` keep working).
- `DeliveryManager.GetWaitingRecipeSOList()` still returns `List<RecipeSO>`;
  `DeliveryManagerSingleUI.SetRecipeSO(RecipeSO)` still builds a plain, non-VIP card.
- All event subscriptions that these scripts add are removed in `OnDestroy`.
