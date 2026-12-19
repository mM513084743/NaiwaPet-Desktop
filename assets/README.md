# 奶蛙素材

所有文件在构建时嵌入程序。替换前保留未改动的原件，修改后运行根目录的 `build.ps1 -Test`。

| 路径 | 用法 |
| --- | --- |
| `laugh/idle.png` | 主角待机。400 × 400 透明 RGBA PNG，身体位置和眼睛位置决定点击及视线跟随效果。 |
| `laugh/0000.png` 起 | 400 × 400 透明 PNG，30 帧/秒，四位连续编号。默认 0000–0478。替换整段时注意移除旧动画多余的尾帧。 |
| `forms/*.png` | 六个伙伴的透明立绘，文件名对应 mouse、chicken、dog、egg、angel、baby。按最长边 352 像素等比缩放，底部对齐到 400 像素画布的第 376 像素。 |
| `audio/common/*.wav` | 新增文件会自动加入通用随机语音。保留 `捧腹大笑.wav` 文件名，内容可替换。 |
| `audio/mouse/*.wav`、`audio/chicken/*.wav` | 各自的专属语音池。 |
| `audio/summon/*.wav` | 召唤音效，只放一个 WAV。 |

音频使用 16 位 PCM WAV。大笑动作以帧数控制时长，建议配音与画面等长。文件名避免英文逗号。替换同位置的立绘或新增语音不需要改 C#。

新动作需要接入播放逻辑。主角逐帧读取见 [OriginalAnimation.cs](../src/OriginalAnimation.cs)，分区、动作触发和菜单见 [PetWindow.cs](../src/PetWindow.cs)。形态、眼睛和点击位置分别见 [PetForm.cs](../src/PetForm.cs) 和 [PetHotspots.cs](../src/PetHotspots.cs)。伙伴的动作曲线与图像变形在 [FormMotion.cs](../src/FormMotion.cs) 和 [SpriteMesh.cs](../src/SpriteMesh.cs)。
