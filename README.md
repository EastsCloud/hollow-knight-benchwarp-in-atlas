# BenchAtlasPad

空洞骑士世界地图长椅传送 · 3.0.0

**必须先安装 [CursorInInventory](https://github.com/EastsCloud/hollow-knight-cursor-in-inventory)**。无需 Benchwarp。[CloseInventoryFix](https://github.com/EastsCloud/hollow-knight-close-inventory-fix) 可单独选装。若已安装 MapChanger，会从本机读取它的 Bench 和 BenchGrey 图标，否则使用菱形标记。

保留原版地图探索进度，标出 49 张长椅的对应房间。共用同一入口的椅子错开显示。只有本存档已记录落座的长椅可传送。沿用 BenchAtlasPad 2.x 存档键，旧存档未记录的椅子需重新坐一次。

| 操作 | 功能 |
| --- | --- |
| 鼠标左键 | 点击已解锁的长椅 |
| 右摇杆左右拨动，回中再拨 | 循环选择已坐过的长椅 |
| 手柄 A | 确认选中的长椅 |
| [ 和 ] / Enter | 键盘选择 / 确认 |
| F8 或按住左摇杆再按下右摇杆 | 显示或关闭列表 |

传送前等待物品栏关闭，切换场景后目标椅子成为复活点。地图点击由 CursorInInventory 提供。升级时替换旧版 DLL，保留原存档和模组设置。

## 安装

目标环境为 Windows 版 Hollow Knight 1.5.78.11833，Modding API 77。请先安装兼容的 Modding API。退出游戏后，将 [BenchAtlasPad.dll](https://github.com/EastsCloud/hollow-knight-benchwarp-in-atlas/raw/refs/heads/main/BenchAtlasPad.dll) 放到以下位置，重新启动游戏。

`hollow_knight_Data/Managed/Mods/BenchAtlasPad/BenchAtlasPad.dll`

## 编译

在 Windows PowerShell 中进入源码目录，运行下方命令。替换成本机的 Managed 目录。需要先安装光标前置，或把已编译的 CursorInInventory 文件夹放在本项目的同级目录。

```powershell
.\build.ps1 -Managed 'D:\Games\Hollow Knight\hollow_knight_Data\Managed'
```

项目只包含模组本身，游戏及依赖程序集请从本机安装目录引用。
