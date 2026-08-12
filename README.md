# 2D Action RPG — Unity 6

A 2D side-scrolling action RPG built in **Unity 6 (6000.0.40f1)** with URP: a
state-machine-driven player controller, a modifier-based stat and damage model,
elemental status effects, and a branching skill tree whose nodes inject upgrade
data into the skills they unlock.

I built this to get hands-on with the parts of an action-RPG that are genuinely
hard to retrofit later — stat aggregation, damage pipelines, and a skill system
where one ability has to behave five different ways depending on what the player
unlocked.

> ### Status: learning project, work in progress
>
> The architecture follows **Udemy — "Create a 2D RPG in Unity"**, which I worked
> through and then extended. This is not an original game design, and it is not a
> finished game: it is one scene, there is no menu, no save system, and no win or
> lose loop. I am publishing it because the systems code is worth reading and I can
> defend every decision in it. Known gaps are listed in [Roadmap](#roadmap) rather
> than left for you to find.

![Gameplay demo](docs/demo.gif)

---

## Tech stack

| Area | Choice |
|---|---|
| Engine | Unity 6 — `6000.0.40f1` |
| Render pipeline | Universal RP `17.0.4` |
| Input | Input System `1.13.0` (generated `PlayerInputSet` C# wrapper) |
| Camera | Cinemachine `3.1.5` |
| 2D | 2D feature set `2.0.1` — Tilemap, Sprite, Pixel Perfect |
| UI | uGUI + TextMesh Pro |
| Scripting | C# 9, .NET Standard 2.1 |
| Scripts | 74 `.cs` files across 12 subsystems |

---

## What's implemented

**Player controller — 11 states.** Idle, Move, Jump, Fall, WallSlide, WallJump,
Dash, BasicAttack, JumpAttack, CounterAttack, Dead. Each state is a class deriving
from `EntityState`; `StateMachine` owns the transition and can be switched off
entirely (`SwitchOffStateMachine`) so death animations can't be interrupted.
Combo attacks queue through a coroutine that waits one frame
(`EnterAttackStateWithDelay`) so the next attack state is entered *after* the
current animation event has finished firing.

**Enemy AI — 7 states** sharing the same `Entity` base and state machine as the
player: Idle, Move, Battle, Attack, Stunned, Dead, plus a Grounded base state.
Because both derive from `Entity`, knockback, flipping, ground/wall detection and
slow-down all work identically for both without duplication.

**Stat system.** `Stat` holds a base value plus a list of named modifiers and
caches its result behind a dirty flag, so `GetValue()` is cheap to call every
frame but recalculates the moment a modifier is added or removed. Modifiers are
keyed by a `source` string, which means a buff can remove exactly its own
contribution without tracking a handle. Stats are grouped into Resource, Major,
Offense and Defense, and seeded from a `Stat_SetupSO` ScriptableObject.

**Damage pipeline.** A single attack resolves through evasion → armor mitigation
→ elemental resistance. Armor uses a diminishing-returns curve
(`armor / (armor + 100)`) capped at 85%, resistances cap at 75%, and the attacker's
armor-reduction stat erodes the defender's effective armor before mitigation is
computed. Major stats feed derived values — Intelligence adds elemental damage and
resistance, Agility adds crit chance and evasion, Vitality adds armor and max
health.

**Elemental status effects.** Fire applies burn as a damage-over-time coroutine
that divides total damage into ticks; Ice applies a slow that scales the player's
move speed, jump force, animation speed *and* attack velocities, restoring the
originals on expiry; Lightning accumulates a charge that discharges as a lightning
strike once it crosses a threshold. Resistances reduce burn damage, chill duration
and shock charge respectively.

**Skill tree.** Nodes declare `neededNodes` (prerequisites) and `conflictNodes`
(mutually exclusive siblings). Unlocking a node locks its conflicts and cascades
that lock down the whole subtree. Connections between nodes are laid out in the
editor, not by hand — see the design note below.

---

## Design note: one skill class, five upgrade paths

The most interesting problem here was the shard skill. It has five mutually
exclusive upgrades — plain, seek-nearest-enemy, three-charge multicast, teleport,
and teleport-that-rewinds-your-health — and the player picks exactly one branch of
the tree.

The obvious approach is a class per variant, or a prefab per variant. I went the
other way: **the tree node injects data into a single skill instance.**

```
UI_TreeNode (unlocked)
      │  skillData : Skill_DataSO      ← ScriptableObject, designer-tunable
      │      └─ UpgradeData { upgradeType, cooldown, damageScaleData }
      ▼
Player_SkillManager.GetSkillByType(skillType)
      ▼
Skill_Base.SetSkillUpgrade(upgrade)     ← rewrites cooldown + scaling in place
      ▼
Skill_Shard.TryUseSkill()
      └─ UnLocked(Shard_Teleport) ? … : …   ← one enum switch picks behaviour
```

**Why this matters:** the skill's tuning data (cooldown, damage scaling, status
build-up) lives in a ScriptableObject that a designer edits without touching code
or prefabs, and the runtime holds exactly one `Skill_Shard` component regardless
of which branch is active. Adding a sixth upgrade is a new enum value, a new SO,
and one `if` — not a new class, prefab and wiring pass.

**The tradeoff, honestly:** `Skill_Shard` accumulates every variant's serialized
fields whether or not the active branch uses them — `shardSpeed`, `maxCharges` and
`shardExistDuration` all sit on the component even when you unlocked plain shard.
`TryUseSkill` is an if-chain rather than polymorphic dispatch. At five variants
this is clearly the cheaper trade; somewhere around a dozen it would invert, and
the right move then is a strategy object per upgrade that the SO references
directly. I would not defend this pattern for a skill list ten times this size.

A smaller detail I'm glad I got right: `UI_TreeConnectHandler` positions node
connectors at edit time from `OnValidate`, but writing to `RectTransform` directly
inside `OnValidate` triggers Unity's "SendMessage cannot be called during
OnValidate" warning and can write during serialization. Deferring through
`EditorApplication.delayCall` moves the layout to the next editor tick, where it
is safe:

```csharp
#if UNITY_EDITOR
    UnityEditor.EditorApplication.delayCall += UpdateConnections;
#else
    UpdateConnections();
#endif
```

---

## Project structure

```
Assets/
├── Scripts/
│   ├── Entity/          Entity, Entity_Health, Entity_Combat, Entity_Stats,
│   │                    Entity_StatusHandler, Entity_VFX      ← shared by both actors
│   ├── Player/          Player, Player_Combat, Player_SkillManager, Player_VFX
│   │   └── PlayerStates/    11 state classes
│   ├── Enemy/           Enemy, Enemy_Skeleton, Enemy_Health, Enemy_VFX
│   │   └── EnemyStates/     7 state classes
│   ├── StateMachine/    StateMachine, EntityState, PlayerState, EnemyState
│   ├── StatSystem/      Stat + Resource/Major/Offense/Defense groups, Stat_SetupSO
│   ├── SkillSystem/     Skill_Base, Skill_Dash, Skill_Shard, Skill_DataSO,
│   │                    SkillObject_Base, SkillObject_Shard
│   ├── UI/              UI_SkillTree, UI_TreeNode, UI_TreeConnectHandler,
│   │                    UI_TreeConnection, tooltips, mini health bar
│   ├── Data/            DamageScaleData, ElementalEffectData
│   ├── Enum/            ElementType, SkillType, SkillUpgradeType, StatType
│   ├── Interface/       IDamgable, ICounterable
│   ├── Parallax/        ParallaxBackground, ParallaxLayer
│   ├── InteractiveObjects/  Object_Chest, Object_Buff
│   └── VFX/             VFX_AutoController
├── Scenes/Game.unity        ← the only scene
├── Data/                    ScriptableObject instances (stat setups, skill data)
├── Prefab/                  Enemy_Skeleton, shard, chests, VFX
└── Graphics/                sprites, tiles, icons  (third-party — see Credits)
```

---

## Running it

1. Install **Unity 6000.0.40f1** (Unity Hub → Installs → exact version matters for
   URP 17 and Cinemachine 3).
2. Clone and open the project folder in Unity Hub.
3. Open `Assets/Scenes/Game.unity` and press Play.

Packages restore automatically from `Packages/manifest.json`. No external SDKs.

### Controls

| Input | Action |
|---|---|
| `W A S D` / Arrow keys | Move |
| `Space` | Jump (and wall-jump while wall-sliding) |
| `Left Shift` | Dash |
| `Left Mouse` | Attack (combos) |
| `Q` | Counter attack |
| `F` | Cast shard spell |
| `L` | Toggle skill tree |

---

## Roadmap

Known gaps, worst first. These are real and I found them while auditing this repo
for release, not hypotheticals.

1. **No enemies are placed in `Game.unity`.** `Enemy_Skeleton.prefab` exists and
   works, but zero instances are instantiated in the scene, so combat, status
   effects and the damage pipeline are currently only exercisable by dragging the
   prefab in manually. This is the single biggest thing between this repo and
   something playable.
2. **Skill tree opens desynced.** `UI.skillTreeEnabled` initialises to `false`
   while the `UI_SkillTree` GameObject is saved active, so the tree is visible at
   startup and the first `L` press does nothing visible — you have to press twice
   to close it.
3. **Ice routes to the wrong effect.** In `Entity_StatusHandler.ApplayStatusEffect`,
   the `ElementType.Ice` branch calls `ApplayBurnEffect(chillDuration, chillSlowMultiplier)`
   instead of `ApplyChillEffect`, so ice deals a tiny burn instead of slowing.
   `ApplyChillEffect` is written and correct — it is simply never called.
4. **Skill points are not persisted and refunds are incomplete.**
   `UI_TreeNode.Refund()` restores points and visuals but carries a
   `// skill manager and reset skill` TODO — the skill itself keeps its upgrade.
   Skill points reset on every play session.
5. **Dead serialized fields.** `Entity_Combat` still exposes `defaultDuration`,
   `chillSlowMultiplier`, `electrifyChargeBuildUp`, `fireScale` and `lightningScale`,
   all superseded by `DamageScaleData`. They compile as five CS0414 warnings.
6. **Typos are baked into public API names** — `IDamgable`, `ApplayStatusEffect`,
   `ReciveKnockback`, `Player_GraoundedState`, `Player_AiredState`. Cosmetic, but
   they are load-bearing identifiers and renaming them touches many files.
7. **No save/load, no menu, no scene flow, no audio.** One scene, straight into play.
8. **No automated tests.** The damage and stat formulas are pure functions of
   `Entity_Stats` and are the obvious first candidates for EditMode tests.

---

## Credits

- **Course:** the core architecture follows a Udemy 2D RPG course, which I worked
  through and then extended. Credit for the underlying design belongs there.
- **Art:** all sprites, tilesets, icons and VFX under `Assets/Graphics/` are
  third-party assets supplied with the course. They are **not** mine and are **not**
  covered by this repository's licence.
- **Engine and packages:** Unity Technologies.

## Licence

The **source code** in `Assets/Scripts/` is released under the MIT Licence — see
[LICENSE.md](LICENSE.md).

Third-party assets bundled in this repository — everything under
`Assets/Graphics/`, `Assets/TextMesh Pro/`, and any course-supplied prefabs or
audio — remain under their original licences and are **excluded** from the MIT
grant. If you plan to reuse anything from this project, reuse the code.
