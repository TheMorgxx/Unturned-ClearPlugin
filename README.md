# ClearPlugin — Unturned plugin (RocketMod)

Stops selected items from dropping on the ground (for example armor, backpacks or faction gear on death), so the map isn't flooded with loot and faction items can't be farmed.

## Features
- Hooks `ItemManager.onServerSpawningItemDrop` and cancels the drop before the item appears — no cleanup timers, zero runtime cost.
- Item list fully configurable by ID.
- Ignores items spawned while the map is loading, so normal loot spawns are not affected.
- Optional console logging of every blocked drop.

## UI
No UI needed.

## Config
```xml
<EnableLogging>true</EnableLogging>
<ItemsToRemove>
  <ItemID>253</ItemID>
  <ItemID>37472</ItemID>
</ItemsToRemove>
```

## Build
Target: .NET Standard 2.1. Put the Unturned / RocketMod DLLs into a `lib` folder next to the project, or:
```
dotnet build -c Release -p:UnturnedLib="D:\path\to\dlls"
```
Game DLLs are not included in this repository.

---
Author: TheMorgxx — Discord `TheMorgxx`. Custom Unturned / Rust plugins on request.
