# EmbyImageLanguageFallback

为 Emby 4.9 图片刮削流程增加“主语言 + 备选语言 + 无语言补位”的图片候选筛选插件。

这个插件不会直接保存图片文件，而是作为 `IRemoteImageProvider` 参与 Emby 的远程图片候选池，聚合上游 provider 的结果后，再按设定的语言规则筛选并返回给 Emby。

## 功能概述

- 支持以下图片类型：
  - `Primary`
  - `Logo`
  - `Thumb`
  - `Banner`
  - `Art`
  - `Disc`
  - `Backdrop`
- 支持以下媒体类型：
  - `Movie`
  - `Series`
  - `Season`
  - `BoxSet`
- 聚合多个图片提供者：
  - `TheMovieDb`
  - `FanArt`
  - `TheTVDB`
- 按如下顺序筛选候选图片：
  1. 主语言
  2. 候选语言
  3. 无语言图片（可配置）
- 可选地把最终入选的“候选语言图片”伪装为英文标签返回给 Emby，以提高被自动采纳的概率
- 提供详细诊断日志，方便排查 provider 返回、语言识别和最终筛选结果

## 当前行为说明

插件当前工作方式如下：

1. 发现并调用 Emby 已注册的上游图片 provider
2. 尝试直接调用 provider 获取远程图片
3. 对部分 provider 使用带 `RemoteImageFetchOptions` 的路径，以提高兼容性
4. 聚合上游结果后，按语言规则筛选
5. 将最终结果返回给 Emby

> 注意：
> 这个插件当前的职责是“影响候选池”，不是“强制写入最终图片文件”。
> Emby 最终是否自动采用某张图片，仍然取决于 Emby 自身逻辑。

## 配置项

插件使用 Emby Simple UI 自动生成配置页面。

当前配置项包括：

### 1. 启用插件

- 类型：布尔
- 说明：关闭后插件不再参与图片候选筛选

### 2. 主选语言

- 类型：字符串
- 默认值：`zh-CN`
- 说明：优先保留该语言的图片

### 3. 候选语言

- 类型：字符串
- 默认值：`ja`
- 说明：当主语言缺失时，使用该语言进行补位

### 4. 允许无语言图片

- 类型：布尔
- 默认值：`true`
- 说明：若主语言和候选语言都没有命中，则允许保留无语言图片

### 5. 将候选语言伪装为英文

- 类型：布尔
- 默认值：`true`
- 说明：将最终入选的候选语言图片在返回给 Emby 前改写为英文标签，以提高 Emby 自动采纳概率

### 6. 启用 TheMovieDb

- 类型：布尔
- 默认值：`true`

### 7. 启用 FanArt

- 类型：布尔
- 默认值：`true`

### 8. 启用 TheTVDB

- 类型：布尔
- 默认值：`true`

### 9. 启用 ProviderManager 兜底

- 类型：布尔
- 默认值：`true`
- 说明：当无法直接调用已注册 provider 时，允许退回旧的 `ProviderManager.GetAvailableRemoteImages(...)` 路径

### 10. 日志等级

- 类型：枚举
- 可选值：
  - `Error`
  - `Warning`
  - `Info`
- 默认值：`Info`

## 语言匹配规则

当前内置了以下语言别名识别：

### 日语

- `ja`
- `ja-JP`
- `ja_JP`
- `jpn`
- `Japanese`

### 简体中文

- `zh`
- `zh-CN`
- `zh_CN`
- `zho`
- `chi`
- `Chinese`

### 英语

- `en`
- `en-US`
- `en_US`
- `eng`
- `English`

同时也会尝试识别 `DisplayLanguage` 中的常见描述，例如：

- `Japanese`
- `English`
- `Chinese`
- `中文`
- `汉语`
- `漢語`

## 安装方式

### 方式一：使用 PostBuild 自动复制

项目文件中已包含构建后复制逻辑：

```xml
<Target Name="PostBuild" AfterTargets="PostBuildEvent">
  <Exec Command="copy $(TargetPath) %AppData%\Emby-Server\programdata\plugins\" />
</Target>
```

构建完成后，DLL 会自动复制到：

`%AppData%\Emby-Server\programdata\plugins\`

### 方式二：手动复制

构建输出文件：

`bin\Release\netstandard2.0\EmbyImageLanguageFallback.dll`

手动复制到 Emby 插件目录即可。

## 构建方法

在项目目录下执行：

```bash
dotnet build EmbyImageLanguageFallback.csproj -c Release
```

当前目标框架：

- `netstandard2.0`

当前依赖：

- `MediaBrowser.Server.Core 4.9.1.90`
- `System.Memory 4.6.3`

## 插件在 Emby 中的位置

插件名称：

- `Image Language Fallback`

插件说明：

- `为 Emby 图片刮削添加主语言与备选语言回退。`

配置页通过 Emby 插件设置页面自动生成。

## 日志说明

当日志等级为 `Info` 时，常见日志包括：

- 插件是否被实例化
- `Supports(...)` 是否命中
- 当前 item 的 provider ids
- 当前启用的 provider
- 每个上游 provider 返回了多少图
- 每个图片类型的语言汇总
- 最终筛选结果
- 返回给 Emby 前是否进行了语言伪装

常见日志关键字：

- `Fallback provider querying item`
- `Fallback provider resolved direct upstream providers`
- `Fallback provider using provider-with-options path`
- `Fallback provider image-type summary`
- `Fallback provider selected`
- `Fallback provider rewritten`
- `Fallback provider returning`

## 已知限制

1. 插件返回的是“候选图片”，不是“最终落盘图片”
2. Emby 最终是否自动采用返回结果，仍可能受到 Emby 自身逻辑影响
3. 某些上游 provider 的不同实现路径在不同 Emby 版本下可能表现不同
4. 当前插件主要针对 Emby 4.9.x 进行适配和测试

## 适用场景

适合以下需求：

- Emby 主语言下图片不足，希望回退到另一种语言
- 希望优先中文，其次日文，再次无语言图
- 希望在不直接写入最终图片文件的前提下，尽可能影响 Emby 的自动图像选择
- 需要详细日志来诊断 TMDB / FanArt / TVDB 的图片抓取行为

## 项目文件

- `Plugin.cs`：插件入口
- `PluginOptions.cs`：插件配置模型
- `FallbackRemoteImageProvider.cs`：远程图片 provider 主逻辑
- `EmbyImageLanguageFallback.csproj`：项目文件

## 备注

如果你后续继续扩展这个插件，建议优先考虑：

- 增加更多语言别名支持
- 增加更细粒度的 provider 策略
- 增加不同图片类型的独立回退规则
- 继续优化 Emby 自动采纳行为的兼容性
