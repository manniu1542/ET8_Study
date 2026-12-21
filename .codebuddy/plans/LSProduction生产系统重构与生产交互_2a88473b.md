---
name: LSProduction生产系统重构与生产交互
overview: 废弃旧的 LSSpawnerUnitComponent 体系，统一用 LSProductionComponent 实现 SpawnerUnit 建筑的生产组件、世界级生产系统、View 表现层，并在选择管理器中为单个已选中的己方生产建筑接入左键生产/右键取消的帧同步输入命令。
todos:
  - id: cleanup-old-spawner
    content: 删除旧 SpawnerUnit 组件、System、View 及 .meta，用 [subagent:code-explorer] 扫描残留引用
    status: completed
  - id: extend-input-struct
    content: 扩展 OneInput.V3TargetPos 与 LSOperaViewComponent 的生产/取消提交方法
    status: completed
  - id: production-component-system
    content: 改造 LSProductionComponent 字段并新建 LSProductionComponentSystem
    status: completed
    dependencies:
      - cleanup-old-spawner
  - id: production-world-system
    content: 实现 LSProductionSystemComponentSystem、生产/取消命令与到点创建
    status: completed
    dependencies:
      - production-component-system
      - extend-input-struct
  - id: production-view-layer
    content: 新建 LSProductionViewComponent 与表现层 System
    status: completed
    dependencies:
      - cleanup-old-spawner
  - id: selection-interaction
    content: 接入选择管理器左键生产与右键取消交互
    status: completed
    dependencies:
      - production-world-system
      - extend-input-struct
      - production-view-layer
---

## 产品概述

重构帧同步 RTS 项目中的建筑生产体系：废弃旧的 `LSSpawnerUnitComponent` 实现，统一使用 `LSProductionComponent` 作为生产建筑逻辑组件；新增世界级生产系统统一管理所有建筑的队列计时与实际单位创建；新增生产表现层脚本；并在选择管理器中接入"单个已选中己方生产建筑"的左键下达生产、右键取消一次生产的交互。

## 核心功能

- 生产建筑依据 `BuildConfig.SpawnerUnit` 与 `SpawnerInterval` 初始化生产配置与间隔，维护队列数、计时帧、出生目标点（LVector3，默认为建筑位置 + 自身横向尺寸 + 1）。
- 世界级生产系统每帧推进所有生产建筑计时；队列到点时调用现有单位创建器生成士兵，出生点为建筑位置 + 横向尺寸 + 1，目标点为集结点。
- 生产命令按 `ParentUnitId` 定位建筑，按该建筑 `BuildConfig.CreateValue` 扣费；取消命令返还同等费用，队列为 0 时不返还。
- 输入结构 `OneInput` 增加 `V3TargetPos`（LVector3），操作组件新增生产/取消命令提交方法。
- 表现层根据生产逻辑数据（队列数、计时进度）刷新 UI，帧同步回滚时同步数据。
- 选择管理器仅在"唯一选中目标、已选中、己方、带生产组件的建筑"时：左键提交生产命令、右键提交取消命令；其余点击保持原有选择/攻击/移动逻辑。

## 技术栈

- Unity + ET 框架（C#），沿用现有 `LSEntity` / `EntitySystem` / `LSEntitySystem` 自研 ECS 模式。
- 帧同步定点数：`Lockstep.Math.LVector3`、`LFloat`，MemoryPack 序列化保证快照与回滚一致。
- 事件分派：`LSInputCommandRegistry` + `ALSInputCommand&lt;T&gt;`；表现层：`AEvent`、`LSUnitComponentViewAttribute` 注册机制。

## 实现方案

**策略：优先复用现有成熟模板，最小化新增模式。**

1. 逻辑组件系统完全仿照 `LSResGeneratorComponentSystem`：以 `[LSUnitComponent("SpawnerUnit")]` 内嵌 Creator 在 `InitBuild` 中读 `BuildConfig` 赋值；删除旧 `LSSpawnerUnitComponentSystem` 的同名注册以消除冲突。
2. 世界级系统仿照 `LSResourceSystemComponentSystem`，但修正其 `building == null && building.IsDead` 的空引用隐患，使用 `||` 并用 `ListComponent&lt;long&gt;` 快照 id 集合，避免遍历中集合变更。
3. 生产/取消命令以 `LSProductionSystemComponent`（已存在的 world 组件）为宿主，仿 `CreateUnitInputCommand` 写法；命令在现有 `LSInputComponentSystem.ProcessRTSCommands` 自动分派，无需改动分派器。
4. 到点创建复用 `LSUnitCreatorComponent.CreateUnit(info, isFree: true)`：因下单时已扣费且生产目标为士兵，传 `isFree: true` 避免二次扣费；不修改 `CreateUnit` 既有逻辑，控制影响范围。
5. 交互判定复用 `LSSelectableViewComponent.IsSelected` 与 `IsLocalUnit`，新增统一 helper 保证"唯一选中 + 已选中 + 己方 + 建筑 + 生产组件"条件，左键追加提交、右键提前拦截，其余路径零改动。

**性能与可靠性**：系统每帧遍历单位一次，O(n)，与资源系统同级；扣费/返还、队列增减均为 O(1)。输入经 MemoryPack 序列化，新增字段使用新的 `MemoryPackOrder(6)`，不影响既有字段顺序；所有 View 引用均做 null 检查，prefab 缺少节点时安全降级。

## 实现细节

- `LSProductionComponent.GatherPoint` 由 `LVector2Int` 改为 `LVector3`，需在该文件引入 `using Lockstep.Math;`。
- `LSProductionComponentSystem.InitBuild`：`ProduceConfigId = config.SpawnerUnit`、`ProduceIntervalFrame = config.SpawnerInterval`、`TimerFrame = 0`、`QueueCount = 0`、`GatherPoint = info.V3Pos + new LVector3(new LFloat(config.scaleX + 1), LFloat.zero, LFloat.zero)`。
- 命令校验链：`ParentUnitId` → `LSUnitComponent.GetChild` → 非空且未死亡 → `Type == Build` → `PlayerId == playerId` → `BuildConfig.Contain(ConfigId)` → 拥有 `LSProductionComponent`。校验失败直接返回，不产生扣费或队列变化。
- 取消命令：仅当 `QueueCount > 0` 时 `--QueueCount` 并 `AddRes(config.CreateValue)`；`TimerFrame` 保持不变。
- 到点创建：`++TimerFrame >= ProduceIntervalFrame` 时归零、`--QueueCount`，构造 `LSUnitCreateInfo { ConfigId = production.ProduceConfigId, PlayerId = building.PlayerId, ParentUnitId = building.Id, V3Pos = 建筑位置 + scaleX + 1, V3TargetPos = production.GatherPoint }` 后调用创建器。
- 删除旧文件必须同时删除对应 `.meta`，避免 Unity 残留。
- 配置生成代码 `BuildConfig.cs` 三份均为只读产物，不手改。

## 架构设计

```mermaid
flowchart LR
    A[选择管理器 左键/右键] --&gt; B[LSOperaViewComponent]
    B --&gt; C[LSClientUpdater.Input]
    C --&gt; D[LSInputCommandRegistry]
    D --&gt; E[LSProductionSystemComponentSystem]
    E --&gt; F[LSProductionComponent 队列与计时]
    E --&gt; G[LSUnitCreatorComponent.CreateUnit]
    F --&gt; H[LSProductionViewComponentSystem]
    G --&gt; I[UnitEvent_Create 表现层]
```

## 目录结构

```
Unity/Assets/Scripts/
├── Model/Share/LockStep/Unit/Component/
│   ├── LSProductionComponent.cs                      # [MODIFY] GatherPoint 改为 LVector3，引入 Lockstep.Math
│   └── LSSpawnerUnitComponent.cs                     # [DELETE] 连同 .meta 删除，旧生产组件
├── Hotfix/Share/LockStep/Unit/Component/
│   ├── LSProductionComponentSystem.cs                # [NEW] 仿资源组件系统；含 Creator/InitBuild/Awake/Destroy/Enqueue/TryTick
│   └── LSSpawnerUnitComponentSystem.cs               # [DELETE] 连同 .meta 删除，释放 "SpawnerUnit" 注册名
├── Model/Share/LockStep/Unit/Systems/
│   └── LSProductionSystemComponent.cs                # [MODIFY] 确认空壳组件定义满足 ILSUpdate，必要时补充字段注释
├── Hotfix/Share/LockStep/Unit/Systems/
│   ├── LSProductionSystemComponentSystem.cs          # [NEW] 世界级生产系统 + ProduceUnit/CancelProduction 命令 + 到点创建方法
│   └── (旧) Hotfix/Share/LockStep/Unit/LSProductionSystem.cs # [DELETE] 连同 .meta 删除，未真正创建的旧实现
├── Model/Share/LockStep/Input/
│   └── LSInput.cs                                     # [MODIFY] OneInput 新增 V3TargetPos 及 Reset/Equals/GetHashCode/ToString 同步
├── Hotfix/Share/LockStep/Unit/
│   └── LSUnitCreatorComponentSystem.cs                # [MODIFY] AddQueueCreateUnit(ref OneInput...) 补传 V3TargetPos
├── ModelView/Client/LockStep/Unit/
│   ├── Component/LSProductionViewComponent.cs        # [NEW] 生产表现组件：持有 UI 引用与同步数据
│   └── LSSpawnerUnitViewComponent.cs                  # [DELETE] 连同 .meta 删除
├── HotfixView/Client/LockStep/Unit/Component/
│   ├── LSProductionViewComponentSystem.cs            # [NEW] Creator + Awake/Destroy/Update/LSRollback，按逻辑组件刷新 UI
│   └── LSSpawnerUnitViewComponentSystem.cs           # [DELETE] 连同 .meta 删除
├── HotfixView/Client/LockStep/Player/
│   └── LSOperaViewComponentSystem.cs                  # [MODIFY] 新增 SubmitProduceUnitCMD / SubmitCancelProductionCMD
└── HotfixView/Client/LockStep/Unit/
    └── LSSelectionManagerComponentSystem.cs          # [MODIFY] 新增唯一生产建筑判定 helper；左键提交生产、右键提交取消
```

## 关键代码结构

```
// LSInput.cs：OneInput 追加字段
[MemoryPackOrder(6)]
public LVector3 V3TargetPos;
```

```
// LSProductionSystemComponentSystem.cs：命令与创建入口签名
[LSInputCommand(LSCommandType.ProduceUnit)]
public class ProduceUnitInputCommand : ALSInputCommand&lt;LSProductionSystemComponent&gt;
{
    public override void Run(LSProductionSystemComponent self, OneInput input, long playerId);
}
public static void SpawnProducedUnit(this LSProductionSystemComponent self, LSUnit building, LSProductionComponent production);
```

## Agent Extensions

### SubAgent

- **code-explorer**
- Purpose: 在删除旧 `LSSpawnerUnitComponent` 体系前后，以 very thorough 级别扫描全工程对该组件、System、ViewComponent 及 `"SpawnerUnit"` 注册名的所有引用与配置表脚本名依赖，确认无残留引用导致编译错误或运行时缺组件。
- Expected outcome: 输出完整的残留引用清单与逐项处理结论，确认 `LSInput.cs`、`LSInputComponentSystem.cs`、`LSUnitViewComponentSystem.cs` 等分派机制无需额外改动，且配置表 `arrScr/arrViewScr` 中的 `SpawnerUnit` 名称由新实现正确接管。