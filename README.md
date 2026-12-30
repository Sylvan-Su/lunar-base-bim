# 🌕 月面基地 BIM · Lunar Base BIM

### 《BIM 在地外建造中的应用与月面基地建模实践》

`Autodesk Revit 2018` · `C# · Revit API` · `DirectShape` · `HotMap3D` · `三维地质建模` · `BIM 技术概论课程设计`

**上篇**是 15 篇文献的综述：梳理 BIM 技术体系、地外建造工艺与原位资源利用、月球与火星栖息地设计、行星地质与工程选址、三维地质建模与 GeoBIM，拆解 BIM 的五条「地球默认假设」。
**下篇**是两套概念模型：在 Revit 2018 中用 C# 插件程序化生成**月面综合基地**与**对应的三维地质体**，共用同一局部坐标，可剖切、可对照。

![月面综合基地 · 总览](figs/基地渲染/总览-英雄.png)

## 📄 课程报告

| 文件 | 说明 |
|---|---|
| [`report/月面基地BIM综合报告.pdf`](report/月面基地BIM综合报告.pdf) | 排版定稿，46 页，14.7 MB |
| [`report/月面基地BIM综合报告.docx`](report/月面基地BIM综合报告.docx) | 可编辑 Word 源稿，14.2 MB |

## ✨ 项目亮点

| 地上基地 | 对应地质模型 | Revit C# 插件 | 成果视图 |
| :---: | :---: | :---: | :---: |
| **2,166** 个图元 · **0** 警告 | **2,171** 个图元 · **0** 警告 | **17** 个源文件 · **2** 个生成入口 | **38 + 8** 张导出 PNG |

- **程序化，不靠手工放样**：`CmdBuild` 生成地上基地，`CmdGeo` 生成地质模型；逐分区调用 Revit API 创建 `DirectShape`，自动保存 `.rvt`、建立命名视图并导出 PNG。
- **同一个局部坐标**：x 向东、y 向北、z 向上，z = 0 为月面，单位 m。两模型共用原点，地上布局与地下层位可以在同一视图中对照。
- **地上**：半径 26 m 的三层核心舱居中，四座半径 15 m 的居住穹顶成环；三层星环与四向空中连桥把核心舱与居住组团连成整体，屋顶设花园与光伏。外围布置温室、综合楼、机库、着陆坪、能源与水冰利用设施、火箭与卫星区、陨石坑观测广场，并在主入口等处设置 `CHINA` 字样与五星红旗。
- **地下**：直径 600 m、深 300 m 的圆域内显式划分三层——月壤层（0 ~ −12 m，3 个亚层）、溅射角砾岩层（−12 ~ −132 m，4 个亚层）、基岩层（−132 ~ −300 m，3 个亚层）；叠加角砾包体、岩脉、冰透镜体、熔岩管与分支、断层、三根钻孔和地表微地貌，顶面保留基地平面投影与钻孔孔位。

## 🖼️ 图件预览

| 三层星环与四座居住穹顶 | 对应地质模型（Revit 2018） |
|---|---|
| [![基地星环四视图](figs/基地星环四视图.png)](figs/基地星环四视图.png) | [![地质模型四视图](figs/地质模型四视图.png)](figs/地质模型四视图.png) |
| **同一坐标：地上基地与地下地质** | **Revit 看模型指南** |
| [![基地地质对应](figs/基地地质对应.png)](figs/基地地质对应.png) | [![Revit 看模型指南](figs/Revit看模型指南.png)](figs/Revit看模型指南.png) |

更多图件在 [`figs/`](figs/)：`基地渲染/` 38 张单视点 PNG（核心舱各层剖轴测、星环、温室、机库、宇航服舱、国旗特写等），`地质模型/` 8 张单视点 PNG（剖切、标注剖面、钻孔、深部近景等）。

## 📦 仓库内容

| 路径 | 内容 |
|---|---|
| [`report/`](report/) | 课程报告定稿：PDF（46 页）与可编辑 DOCX |
| [`figs/`](figs/) | 59 张 PNG：Revit 导出视图、四/六视图拼图、剖面图、HotMap 截图与看模型指南 |
| [`models/revit/`](models/revit/) | 正式 Revit 2018 模型：`月面基地_综合.rvt`（41.6 MB）、`月面地质_对应模型.rvt`（9.0 MB） |
| [`models/hotmap/`](models/hotmap/) | 交换网格 `月面基地_综合.3ds`（13.0 MB）、`月面地质_对应.3ds`、HotMap 原生 `月面地质_HotMap原生.skf`，以及 3DS 材质引用的纯色贴图 `T00.PNG`–`T41.PNG` |
| [`models/terrain/`](models/terrain/) | LOLA 地形点表 10 个 CSV（50 m / 100 m 两档，5 种地表）与 `site04.json` |
| [`data/pgda_site04/`](data/pgda_site04/) | PGDA Site04 LOLA 5 m/px 极区 DEM（`Site04_5mpp_surf.tif`）、对照 `Site01_5mpp_surf.tif` 与原始点云 `Site04.xyzi` |
| [`revit/`](revit/) | 插件源码 [`src/`](revit/src/)（17 个 C# 文件）、已编译的 `LunarBIM.dll`、加载清单 `LunarBIM.addin` 与代码签名证书 `lunarbim.cer` |
| [`tools/`](tools/) | 数据处理、地形点表导出、图件合成与报告生成的 Python / PowerShell 脚本 23 个 |
| [`dynamo/`](dynamo/) | Dynamo 地质块体试验脚本 `geology_block.py` |

> **HotMap3D 综合基地原生工程（121 MB）**：超过 GitHub 单文件 100 MB 的限制，不随仓库提交，作为 Release 附件提供 → [`LunarBase_Comprehensive.skf`](https://github.com/liuyun-jay/lunar-base-bim/releases/download/v1.0/LunarBase_Comprehensive.skf)（即 `月面基地_综合.skf`，GitHub 附件名不支持中文）。仓库内保留了轻量交换网格 `.3ds` 与地质模型的原生 `.skf`。

## 🔬 技术路线

| 环节 | 实现 | 主要文件 |
|---|---|---|
| 场地与地形 | 读取 LOLA 5 m DEM，按坡度与起伏筛选 6 km 场地，导出 50 m / 100 m 点表并导入 Revit | `tools/site.py`、`tools/export_csv.py`、`models/terrain/` |
| 地上基地 | `CmdBuild` → `Build.Run`，按场地、核心舱、舱外配套、生产生活设施、星环与标识分区生成 | `revit/src/App.cs`、`Build.cs`、`Site.cs`、`Hub.cs`、`Interiors.cs`、`Parts.cs`、`StarRing.cs`、`Expansion.cs`、`SciFi.cs`、`Vehicles.cs` |
| 地质模型 | `CmdGeo` 独立生成三层主体与亚层、包体、岩脉、冰透镜体、熔岩管、断层、钻孔、剖切副本、投影与微地貌 | `revit/src/App.cs`、`GeoModel.cs`、`Geo.cs`、`GeoCut.cs`、`GeoDetail.cs` |
| 视图与出图 | 创建命名三维视图，设置相机、裁剪、剖切框、着色与背景，导出 PNG | `revit/src/Views.cs`、`Build.cs` |
| 交换与轻量预览 | 写出 3DS 交换网格与纯色材质贴图，在 HotMap3D 中轻量预览 | `revit/src/ThreeDs.cs`、`models/hotmap/` |
| 图件与报告 | 四/六视图拼图、带标注剖面、轴测示意、图版合成，生成 DOCX 并导出 PDF | `tools/make_*.py`、`tools/section_draw.py`、`tools/build_report_docx.py` |

> 报告上篇把五条「地球默认假设」与月面实际逐条对照：① 有海平面基准与国家坐标网；② 有气象数据与 24 小时日照周期；③ 混凝土、钢材有设计值与规范；④ 人员与机械可进入现场；⑤ 实时通信的数字孪生。它们在月面都不成立——**BIM 的方法可以迁移，适用条件不能照搬**。

## 🚀 打开与复现

**直接看模型**：安装 Autodesk Revit 2018，打开 [`models/revit/月面基地_综合.rvt`](models/revit/月面基地_综合.rvt) 与 [`models/revit/月面地质_对应模型.rvt`](models/revit/月面地质_对应模型.rvt)，文件内置命名三维视图。暂不装 Revit 可先看 [`figs/Revit看模型指南.png`](figs/Revit看模型指南.png)。

**轻量预览**：用 HotMap3D 打开 `models/hotmap/` 下的 `.skf` / `.3ds`；综合基地的 HotMap 原生工程请到 [Releases · v1.0](https://github.com/liuyun-jay/lunar-base-bim/releases/tag/v1.0) 下载 `LunarBase_Comprehensive.skf`。打开 3DS 时若提示贴图，请让同目录的 `T00.PNG`–`T41.PNG` 随文件一起。

**从源码构建**：`revit/src/` 是插件源文件，仓库未附 `.csproj`。新建引用 Revit 2018 `RevitAPI.dll`、`RevitAPIUI.dll` 的 C# 类库项目，加入全部 `.cs` 编译为 DLL。安装时把 [`revit/LunarBIM.addin`](revit/LunarBIM.addin) 复制到 `%APPDATA%\Autodesk\Revit\Addins\2018\`，并把其中的 `<Assembly>` 改为本机 DLL 绝对路径。生成入口为 `CmdBuild`（地上基地）与 `CmdGeo`（地质模型）；在日志目录的 `AUTORUN.txt` 中写 `BUILD` 或 `GEO` 可触发批处理。

**复现图件与报告**：`tools/` 中的脚本默认路径写的是作者本机目录（如 `D:\Desktop\BIM课程\data\...`），运行前请改成自己的仓库路径；Python 依赖以 NumPy、Matplotlib、Pillow、python-docx 为主。

## ⚠️ 适用范围与边界

- 本项目是 **BIM 技术概论课程设计**：上篇为文献综述，下篇为 Revit **概念模型**展示，不是工程勘察、设计或施工文件。
- 两模型的对照只在同一**局部坐标系**内成立，不是真实场址坐标，也未做结构、热学或辐射验算。
- 地质层厚与层序参照嫦娥四号着陆区公开认识作**教学性设定**，不是钻孔插值或场址实测；三根钻孔为几何示意。
- 模型以 `DirectShape` 直接形体为主，缺少原生建筑族的类型语义；程序生成只实现了**部分参数化**——尺寸与布置可调，材料性能、辐射厚度等约束并未进入方程。
- 月壤烧结体等材料目前只有试验值，缺少设计值、分项系数与验收标准；这是报告讨论的缺口之一。

---

**课程**：BIM 技术概论　·　华北水利水电大学 地球科学与工程学院　·　地质工程（汪胡桢实验班）　·　2026 年 12 月
**作者**：苏世龙（[liuyun-jay](https://github.com/liuyun-jay)）、杜家赫
