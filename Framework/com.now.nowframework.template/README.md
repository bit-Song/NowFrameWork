# NowFrameWork Template

Boot 接入与 `GameEntry` 门面。安装后配合框架包使用。

## 依赖

- com.now.nowframework.core / assets / assets.addressables / unity / ui.ugui / audio / input
- com.cysharp.unitask
- com.unity.addressables
- com.unity.ugui

## 接入

1. 安装本包与上述依赖。
2. 场景里放 `BootFlow`，并添加 `TemplateBootstrap`。
3. `BootFlow.Project Entry` 指向 `TemplateBootstrap`。
4. 创建 `UiCatalog`（Create → NowFrameWork/UI/UI Catalog），填面板 ID 与地址，拖到 `BootFlow.UiCatalog`。
5. 面板 Prefab 根挂 `UiView` 派生脚本与 `UiPanelDefinition`，登记为 Addressable。
6. 菜单 **NowFrameWork → UI → 收集面板定义** 生成 Catalog。
7. Play。

## 说明

- UiRoot 与 EventSystem 由 Boot 自动创建，无需手动摆。
- 业务代码只调用 `GameEntry.OpenPanelAsync` / `ClosePanelAsync`。

## 示例（Samples~/Template）

Package Manager 里 Import **Template** 示例后：

1. 菜单 **NowFrameWork → Template → 配置示例工程**
   - 登记 Home / Modules / Settings / Toast / Cube / Config / Fixture / bgm / sfx 的 Addressables 地址
   - 把 Template.scene 加入构建列表
2. 打开 `Scenes/Template.scene`，Play。

示例会创建 UiRoot 与 EventSystem，并演示页面、弹窗、Toast、资源、池、场景、事件、计时器、HFSM、音频、本地化、输入。

> 示例资产保留原 GUID，仅用于新工程导入；不要在已有完整示例的工程里重复导入。
