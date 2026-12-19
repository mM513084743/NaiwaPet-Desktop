# 奶蛙桌宠 · 互动版

> **仅供学习交流，禁止商用。** 请勿将本互动版用于付费分发、商业捆绑或广告推广。此声明适用于维护者有权限制的新增内容。第三方作品遵循各自许可，公开下载不代表已获得第三方授权。

[下载 Windows x64 便携版](https://github.com/mM513084743/NaiwaPet-Desktop/releases/latest/download/NaiwaPet-Windows-x64.zip) · [素材来源、作者与许可](#来源)


Windows 10/11 x64，使用系统 .NET Framework 4.x 和 WPF。双击 `dist/奶蛙互动版.exe` 即可，也可单独复制此文件。运行时不联网，设置保存在 `%LOCALAPPDATA%\MilkFrogPet\settings.json`。

## 互动

慢拖到任意高度或停稳再松手都可以摆放奶蛙。只有快速甩出时松手，奶蛙会下落、碰壁并弹跳。右键关闭「物理效果」可自由摆放。「锁定位置」会暂停拖动、点脚行走和散步。连续戳肚子五次会触发委屈反应。


| 操作 | 反应 |
| --- | --- |
| 点头部或嘴巴 | 随机语音，奶鼠和奶鸡有专属音频 |
| 单击身体 / 双击身体 | 肚子回弹并触发语音 / 捧腹大笑 |
| 点脚 / 按住拖动 | 走向点击处 / 改变位置 |
| 形态切换按钮 | 在奶蛙、奶鼠、奶鸡、奶狗、奶蛋、天使奶蛙和小奶蛙间切换 |
| 右键菜单中的伙伴选项 | 召唤全体、再次翻倍、收回 |
| 右键 | 点播或停止动作、调整音量、静音、散步、暂停待机、置顶、大小、隐藏和退出 |
| 双击托盘图标 | 召回隐藏的奶蛙 |

首次启动使用奶蛙。手选形态会保存。主角使用逐帧大笑动画，其他形态保留各自动作。声音从内嵌的本地语音库抽取，随机抽到笑声时也会触发大笑。

## 待机表情包

可调表情包长边（60～400 逻辑像素）、头顶间距（0～220 逻辑像素）和透明度（0～95%）。透明度越高越淡，边框一起变化。调整不改变奶蛙大小。空间不足时自动适配，关闭设置窗口后保存。

表情包在奶蛙正上方独立显示，不遮挡角色，也不拦截鼠标。靠近屏幕顶部时自动缩小，空间不足时暂时隐藏。右键「显示头顶表情包」可随时关闭或开启，记住选择并保留图片。

右键奶蛙或托盘图标，选择「待机表情包」。用「添加图片」多选，或直接把图片拖进这个窗口。导入会复制文件并跳过同名文件，原图不变。也可以点「打开文件夹」，直接增删 `%LOCALAPPDATA%\MilkFrogPet\表情包` 内的图片。无需重启或重新构建。

- 支持 GIF、PNG、JPG、JPEG、BMP。按文件名顺序循环，建议用 01、02 等前缀排序。GIF 按自身帧延时播放，静态图片等比例显示。
- 默认每 5 秒切换，可调 1～60 秒。间隔短于动图时长会提前切换。只有一张 GIF 时连续循环。设置随关窗保存。
- 散步、拖拽和互动优先。关闭轮播、清空目录或没有可播放的图片时，自动恢复奶蛙。「暂停待机动作」也会暂停轮播。
- 忽略损坏的文件，以及超过 32 MiB、2400 万像素或 1500 帧的单张图片。为了控制内存，大图和长动图按比例缩小显示。

## 素材和构建

[素材目录说明](assets/README.md) 列出了图片尺寸、语音格式和动作对应的源码。修改后在仓库目录运行以下命令。构建会自动打包素材，使用系统 C# 编译器，无须另备原版程序。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

`-Test` 先在独立设置目录静音检查所有帧、形态、声音、点击分区、伙伴、窗口和偏好保存。省略此参数只构建。构建产物在 `dist`，中间文件在 `build`。重新构建前请退出从这个目录启动的奶蛙。

## 来源

- **互动版整理与维护** — [mM513084743](https://github.com/mM513084743)。本版加入独立头顶表情包、黄绿界面、位置锁定和甩动反馈。
- **上游包装层作者** — [ZuiliangLiu](https://github.com/ZuiliangLiu)，项目 [naiwa-token-pet](https://github.com/ZuiliangLiu/naiwa-token-pet)。其 MIT 许可及版权声明原文见 [上游许可](LICENSE)。该许可不应被推定适用于全部素材和本版新增内容。
- **原版桌宠与素材** — 奶氏桌宠（MilkFrog 10.30）。角色立绘（`assets/forms`）、待机与大笑帧（`assets/laugh`）、语音和音效（`assets/audio`）均来自下列发布包内嵌程序集。未能核实原版程序开发者、角色设计者、各动画及音频创作者的个人署名与再分发许可。相关权利归各自原作者或权利人所有。
- **署名补充或权利反馈** — 请通过 [Issues](https://github.com/mM513084743/NaiwaPet-Desktop/issues) 提供对应文件名与可核实的原作链接，便于核对、补署名或移除。


从 [ZuiliangLiu 的仓库](https://github.com/ZuiliangLiu/naiwa-token-pet) 精简。原 Git 仓库只含外层启动代码。互动代码由该仓库 [v1.0.0 发布包](https://github.com/ZuiliangLiu/naiwa-token-pet/releases/tag/v1.0.0) 中的 MilkFrog 10.30 内嵌程序集，经 ILSpy 9.1 还原并整理。保留原版互动，移除非桌宠模块，双击身体改为大笑。图片和音频直接取自同一程序集。

上游包装层许可见 [LICENSE](LICENSE)。原版核心、角色、动画和声音的权利各归原作者，未核实它们另有统一开放许可。请在获得相应许可后再分发。

- 上游发布包 SHA-256 `a9e5c9abfca5083023cc82ba2093ff2422b5f7a24ae0ea9c0d3cd4d5e6c1386e`
- 原版内嵌程序集 SHA-256 `1664fa16a499db78fbd53dab39429eb627fb65828e292029b03242f764f490a3`

## 参考项目与致谢

以下项目作为设计与实现参考。实际使用的核心及素材来源见上文。

- [dcjaychou-design/NaiWaPet](https://github.com/dcjaychou-design/NaiWaPet) — 奶蛙桌宠的功能与交互设计。
- [CHENGONGSHUO/Naiwa](https://github.com/CHENGONGSHUO/Naiwa) — 参考视频、素材来源线索和 WinUI 3 播放示例。
- [ayangweb/BongoCat](https://github.com/ayangweb/BongoCat) — 托盘交互与桌面应用发布体验。
- [liwenka1/bongo-cat-next](https://github.com/liwenka1/bongo-cat-next) — 动画资源与桌宠逻辑分层。
- [gil/shimeji-ee](https://github.com/gil/shimeji-ee) — 行为式桌宠、漫游与物理反馈。
- [KurtVelasco/Desktop_Gremlin](https://github.com/KurtVelasco/Desktop_Gremlin) — WPF 透明桌宠实现。
- [mmexile/nailong-pet](https://github.com/mmexile/nailong-pet) — 甩动、碰撞回弹和连续点击反馈。

