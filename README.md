# EmbyImageLanguageFallback
为 Emby 4.9 图片刮削流程增加“主语言 + 备选语言 + 无语言补位”的图片候选筛选插件。
这个插件不会直接保存图片文件，而是作为 `IRemoteImageProvider` 参与 Emby 的远程图片候选池，聚合上游 provider 的结果后，再按设定的语言规则筛选并返回给 Emby。

## 功能概述
- 支持所有刮削图片
- 按如下顺序筛选候选图片：
  1. 主语言
  2. 候选语言
  3. 无语言图片（可配置）
- 可选地把最终入选的“候选语言图片”伪装为英文标签返回给 Emby，以提高被自动采纳的概率（默认开启）
- 支持TVDB，TMDB和Fanart
> [!WARNING]
> 目前无法与Emby的Bangumi lite插件混合刮削海报，会被强制替换为bangumi的海报，在媒体库刮削选项中禁用其刮削图像即可（依然可以使其刮削元数据）

## 使用方式
将release中的dll文件下载并拖至Emby的插件文件夹，然后重启服务器，媒体库中会出现名为Image Language Fallback的元数据下载器，只需开启它即可
经验证在Emby版本4.9.3.0上可用，其他版本不保证可用
