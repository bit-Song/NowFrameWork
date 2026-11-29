# NowFrameWork Bundle

一个包包含全部运行时模块与模板示例：

- core / unity / assets / assets.addressables / audio / input / input.inputsystem / ui.ugui / diagnostics
- Boot、GameEntry、TemplateBootstrap
- Samples~/Template 示例

## 安装

在目标工程 `Packages/manifest.json` 加一条：

```json
"com.now.nowframework": "https://github.com/bit-Song/NowFrameWork.git?path=Framework/com.now.nowframework#framework-0.1.0"
```

或 Package Manager → Add package from disk，选择本目录的 `package.json`。

## 使用

1. Package Manager 里 Import **Template** 示例
2. 菜单 **NowFrameWork → Template → 配置示例工程**
3. 打开 `Scenes/Template.scene`，Play

## 可选模块

- DOTween 过渡（`com.now.nowframework.ui.dotween`）未包含在本包内，需要时单独安装并准备 DOTween。
