<div align="center">

# 奶蛙桌宠

**轻戳肚子看它回弹，双击让它捧腹大笑。**

Windows 10 / 11 x64 · 解压即用 · 离线运行

[**下载 Windows 便携版**](https://github.com/mM513084743/NaiwaPet-Desktop/releases/latest/download/NaiwaPet-Windows-x64.zip)　·　[版本记录](https://github.com/mM513084743/NaiwaPet-Desktop/releases)　·　[反馈问题](https://github.com/mM513084743/NaiwaPet-Desktop/issues)

</div>

| 待机 | 单击肚子 · 回弹 | 双击身体 · 捧腹大笑 |
| :---: | :---: | :---: |
| ![奶蛙待机，头顶是形态切换按钮](docs/media/idle.png) | ![单击后肚子轻轻弹动](docs/media/poke.gif) | ![奶蛙双手捧腹大笑](docs/media/laugh.gif) |

> 以上画面采集自运行中的桌宠。为方便预览，透明窗口加了浅色衬底。实际使用时，奶蛙直接站在桌面上。GIF 无声，程序内可调节音量或静音。

## 第一次见面

1. 下载上方的便携版 ZIP，解压后双击 **奶蛙互动版.exe**。
2. 按住奶蛙慢慢拖到喜欢的位置，松手就能放稳。想让它弹起来，试试快速甩出去。
3. 右键奶蛙打开菜单。找不到奶蛙时，双击系统托盘里的奶蛙图标即可召回。

## 和奶蛙玩

| 试试这样做 | 奶蛙的反应 |
| --- | --- |
| 点头或嘴巴 | 随机说话，奶鼠和奶鸡还有专属语音 |
| 连续戳肚子五次 | 短暂发抖，露出委屈的颜文字 |
| 点脚 | 走向点击的位置 |
| 快速甩出 | 撞到屏幕边缘会挤压、反弹，落地后慢慢停下 |
| 点头顶的切换按钮 | 在七种形态之间切换，下次启动记住选择 |
| 右键选「召唤伙伴 / 翻倍」 | 叫伙伴来玩，再点一次数量翻倍，选「收回所有伙伴」恢复单只 |

喜欢安静陪伴时，在右键菜单打开 **锁定位置**，奶蛙就会暂停拖动、点脚行走和自动散步。只想取消甩动，关闭 **物理效果** 即可。

## 给奶蛙配表情包

右键奶蛙或托盘图标，打开 **待机表情包**。把图片拖进面板，或者点 **添加图片** 多选。奶蛙闲下来时，表情包就在头顶循环播放，不遮住角色，也不会挡住鼠标点击。

| 七种形态 | 待机表情包 | 右键菜单 |
| :---: | :---: | :---: |
| <img src="docs/media/picker.png" alt="七种桌宠形态选择界面" width="298"> | <img src="docs/media/stickers.png" alt="表情包导入和四个调节滑块" width="312"> | <img src="docs/media/menu.png" alt="奶蛙右键菜单" width="212"> |

- **播放顺序**　支持 GIF、PNG、JPG、JPEG 和 BMP。按文件名循环，可用 `01`、`02` 前缀排序。
- **切换速度**　每张停留 1～60 秒，默认 5 秒。GIF 按原速播放。想看到完整动作，可把切换间隔调到比动图更长。
- **大小和位置**　表情包长边可调 60～400，头顶间距可调 0～220，单位为逻辑像素。透明度可调 0～95%。这些设置不会改变奶蛙大小。
- **暂时隐藏**　取消勾选「显示头顶表情包」即可保留收藏。互动时或屏幕上方空间不足时，表情包也会暂时隐藏。

<details>
<summary>本地设置与表情包备份</summary>

在资源管理器地址栏输入 `%LOCALAPPDATA%\MilkFrogPet`。偏好保存在 `settings.json`，导入的图片保存在 `表情包` 文件夹。导入时复制原图，跳过同名文件。也可以从设置面板点「打开文件夹」直接管理图片。

</details>

<details>
<summary>从源码构建与测试</summary>

使用 Windows x64、.NET Framework 4.x 和 WPF。下载 [主分支完整源码](https://github.com/mM513084743/NaiwaPet-Desktop/archive/refs/heads/main.zip)，解压后在项目根目录运行以下命令。

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

测试使用独立设置目录，覆盖动画、互动、物理反馈和偏好保存。省略 `-Test` 可直接构建。输出为 `dist\奶蛙互动版.exe`。重新构建前请退出该目录中运行的程序。

[程序代码](src/) · [素材目录与格式](assets/README.md) · [测试代码](tests/Check.cs)

</details>

## 参考项目与致谢

感谢以下项目为桌宠的设计与实现提供思路。

- [dcjaychou-design/NaiWaPet](https://github.com/dcjaychou-design/NaiWaPet) — 奶蛙桌宠的功能与交互设计。
- [CHENGONGSHUO/Naiwa](https://github.com/CHENGONGSHUO/Naiwa) — 参考视频和 WinUI 3 播放示例。
- [ayangweb/BongoCat](https://github.com/ayangweb/BongoCat) — 托盘交互与桌面应用发布体验。
- [liwenka1/bongo-cat-next](https://github.com/liwenka1/bongo-cat-next) — 动画资源与桌宠逻辑分层。
- [gil/shimeji-ee](https://github.com/gil/shimeji-ee) — 行为式桌宠、漫游与物理反馈。
- [KurtVelasco/Desktop_Gremlin](https://github.com/KurtVelasco/Desktop_Gremlin) — WPF 透明桌宠实现。
- [mmexile/nailong-pet](https://github.com/mmexile/nailong-pet) — 甩动、碰撞回弹和连续点击反馈。

---

**仅供学习交流，禁止商用。** 第三方内容遵循各自适用的许可条款。
