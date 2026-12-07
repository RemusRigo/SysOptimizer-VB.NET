# SysOptimizer
SysOptimizer: a Windows utility that repairs and optimizes the system



## 👤 Author

* [@remusrigo](https://github.com/RemusRigo)
* [@remusrigo](https://sourceforge.net/u/remusrigo/profile)



## ✨ Features

* Clean/Repair:
  * Microsoft Configuration Manager (SCCM)
  * Windows Icon cache
  * Windows Photo Viewer
  * Windows Search (Indexing service)
  * Windows Update

* Stop/Restore services:
  * Connected User Experiences And Telemetry
  * Delivery Optimization
  * Downloaded Maps Manager
  * Program Compatibility Assistant Service
  * SysMain (Superfetch)
  * Windows Health And Optimized Experiences
  * Windows Search/Indexing Service
  * Windows Subsystem for Linux (WSL) service
  * WSAIFabricSvc

* Registry:
  * Content Delivery Manager: suggested apps, tips, welcome experience, suggested content in Settings
  * Control Panel: disable StickyKeys
  * Notifications: "Suggest ways to get the most out of Windows"
  * Start Menu: disable Bing Search

* Apps:
  * Microsoft Edge policies: default browser prompts, shopping assistant, first run experience, new tab page content

* Each option shows its Windows default; options that need administrator rights are shown only when running as administrator
* Logs actions to a file
* Use Ctrl+Tab to switch between File System/Apps/Registry/Repair
* Use Ctrl+# to switch between: Ctrl+1: File System, Ctrl+2: Apps, Ctrl+3: Registry, Ctrl+4:Repair

## ⚙️ User's Guide

See the [User's Guide](Users%20Guide.md) for downloads, runtimes, installation and usage.



## 🛠️ Statistics

![Lang](https://img.shields.io/badge/Language-VB.NET-blue)
<br>
![API](https://img.shields.io/badge/API-AdvAPI32-lightblue)
![API](https://img.shields.io/badge/API-NTDLL-lightblue)
<br>
![Runtime](https://img.shields.io/badge/Runtime-.NET%208.0-lightblue)
![Runtime](https://img.shields.io/badge/Runtime-.NET%2010.0-lightblue)
<br>
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio-purple)
<br>
![status](https://img.shields.io/badge/status-in%20progress-orange) 
<br>
![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/RemusRigo/SysOptimizer-VB.NET/total)



## 🗺️ Roadmap

* 2026-11-29: Add: Start to implement new UI
* 2026-11-21: Add: Repair: Windows Photo Viewer (for current user)
* 2026-11-21: Add: Implement new class for building items and running actions from ![SysPurge-VB.NET](https://github.com/RemusRigo/SysPurge-VB.NET) 
* 2026-10-07: Add: Clean/Repair: Microsoft Configuration Manager (SCCM)
* 2026-08-24: Add: Clean/Repair: Windows Icon cache
* 2026-08-21: Fix: Implement CheckBox into ListView
* 2026-08-20: Add: Registry: Disable Bing Search in Start Menu
* 2026-08-20: Add: Split project in 4 categories
* 2026-07-17: Add: Stop Windows Search service
* 2026-07-17: Add: Windows Search
* 2026-07-17: Add: Windows Update
* 2026-07-17: Add: Repair: Windows Update
* 2026-06-25: NOK: Implement CheckBox into ListView
* 2026-06-25: Add: Implement CheckBox into ListView
* 2026-06-25: Add: Implement Logger class
* 2026-06-25: Add: Implement OSVersion class
* 2026-06-25: Project started
