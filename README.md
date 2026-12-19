# Welding, Smelting, and Soldering

<div align="center">

![Project Logo](images/banner.png "Logo")

</div>

Adds new items, recipes, and minigames to make crafting and using advanced technology more immersive.

## Overview

Adds three new crafting qualities: **Soldering**, **Forge**, and **Welding**.

Several recipes now additionally require **Soldering** and **Heat Source**.

Refining scrap, copper, and titanium now requires **Forge** and **Hammering**.

Items that require refined Scrap or Titanium now require **Welding**. This mod adds an electric welder, and the mini laser drill now has an alternate mode where it can operate as a welding tool. This consumer-focused revision of the mini laser drill also makes it slightly lighter and easier to come across.

## Requirements

Supports only the full release of **Casualties Unknown**. Compatibility has only been verified with game version 1.0.2.

Requires BepInEx version 5.4.21 or later with BepInEx installed in .../Casualties Unknown/BepInEx/plugins (in the full steam release folder).

Requires CUCoreLib v1.2 or greater (i.e. "nightly").

## Releases

Grab the latest release from the GitHub Releases page or from the mod page on Nexus mods.

## Building from Source

This project is based on the [Casualties Unknown Mod Template](https://github.com/jimmyking9999999/CCLScavTemplate). Building this project is identical to the process documented for the template.

## Installation

Install `WeldingSmeltingSoldering.dll` and additional localization files in the BepInEx plugins directory:

```text
Casualties Unknown/
└── BepInEx/
    └── plugins/
        └── WeldingSmeltingSoldering/
            ├── WeldingSmeltingSoldering.dll
            ├── EN-com.Wolfenspice.WeldingSmeltingSoldering.json
            ├── zh-CN-com.Wolfenspice.WeldingSmeltingSoldering.json
            ├── ru-RU-com.Wolfenspice.WeldingSmeltingSoldering.json
            └── ...
```

## New Items

### Raw Clay

Dropped by breaking clay blocks. Raw clay is combinable similar to scrap.

### Soldering Iron

![Soldering Iron](images/solderingiron.png "Soldering Iron")

A primitive soldering iron, similar to those used during the bronze age. Crafting with circuit boards and wires now requires this tool and a heat source.

### Clay Furnace

![Clay Furnace](images/clayfurnace.png "Clay Furnace")

A clay furnace that can reach temperatures high enough for metallurgy. Also works as a more reliable heat source, as it lasts longer and provides more uses than a standard campfire.

### Electric Stove

![Electric Stove](images/electricstove.png "Electric Stove")

A simple battery-powered stove with a heated coil. Can be used as a lightweight portable heat source for cooking and soldering.

### Portable Furnace

![Portable Furnace](images/furnacepack.png "Portable Furnace")

An advanced portable smelting forge with a thermostat. Works as a portable heat source for cooking and can reach temperatures high enough for metallurgy. Provides a small light source and some warmth for the wearer and anyone nearby.

### Electric Welder

![Electric Welder](images/electricwelder.png "Electric Welder")

A handheld electric welding tool. Lightweight and convenient for crafting and prosthetic repair.

### Thermite

![Thermite](images/thermite.png "Thermite")

A pyrotechnic mixture of various metals. Can be added to a crucible for use as a portable smelting source.

Can also be ignited with a fire starter or lighter by using the thermite in the inventory. Once ignited, it will burn through material directly underneath it. Highly effective at punching through steel and heat-resistant alloy.

Be careful not to stand too close while it is burning! Standing too close will inflict burns and eventually will inflict blindness.

Blindness can be avoided by:

- Standing away from the flame.
- Looking away from the flame (i.e. safety squint!)
- Wearing a blindfold.
- Wearing protective eyewear from the Prosthetics mod if it is installed.
- Having a prosthetic eye from the Prosthetics mod if it is installed.

### Volatile Thermite

![Volatile Thermite](images/volatilethermite_1.png "Volatile Thermite")

![Volatile Thermite](images/volatilethermite_2.png "Volatile Thermite")

An especially volatile thermite mixture. Has more uses than standard thermite and burns hotter and faster.

### Crucible

![Crucible](images/crucible.png "Crucible")

A portable smelting crucible. Uses thermite as its fuel source.

A crucible starts at 0% condition, making it unusable for smelting initially. To add fuel, use thermite to repair it.

![Crucible Repair](images/cruciblerepair_2.png "Crucible Repair")

## Changes to Existing Items

### Soldering and Heat Source

Crafting the following items now requires soldering and a heat source:

- Circuit Board (repair)
- Drill Repair Kit
- Flashlight
- Head Lamp
- Terrain Scanner
- Geiger Counter
- Hand Crank
- Bone Welding Tool
- P.E.O Limb
- Mini Laser Drill
- Medium Battery
- Large Battery
- L.R.D
- A.E.D
- Manual Defibrillator
- Mini Flesh Rebuilder
- Plasma Cutter
- Watch
- MP3 Player

This list includes items that may only be craftable with the addition of mods.

### Forge and Hammering

Crafting the following items now requires a forge (clay furnace or portable furnace) and a tool with hammering:

- Processed Copper
- Scrab Tube
- Scrap Panel
- Wrench
- Machete
- Pickaxe
- Titanium Slab
- Titanium Rod
- Titanium Sheet
- Titanium Pickaxe
- Titanium Machete
- Titanium Multitool

Additionally, a new recipe allows creating scrap cubes using a forge instead of biochem fluid.

![Scrap Cube Forge](images/scrapcube.png "Scrap Cube Forge")

### Welding

Crafting the following items now requires a tool with welding capabilities (either the electric welder or the mini laser drill).

- Scuba Diving Gear
- Scaffolding Pack
- Steel Prosthesis
- P.E.O Limb
- Plasma Cutter

### New Recipes

Because bowls are required to craft the crucible, this mod adds several new recipes for them.

The condition indicated is the amount of soup that the bowl comes with initially. Sorry, no soup for you.

![Bowl](images/bowl_1.png "Bowl")

![Bowl](images/bowl_2.png "Bowl")

## New Prosthetic Repair Minigames

The prosthetic repair minigame has been replaced with a new one that requires a welding tool. Each limb to repair (shoulder, forearm, hand, thigh, calf, foot) gets its own unique artwork for the minigame.

![Prosthetic Minigame](images/prostheticminigame.png "Prosthetic Minigame")

To repair a prosthetic, you must have either an electric welder or a mini laser drill.

The minigame will prioritize the tool in the right hand, then a tool in the left hand, then a tool in the mouth, then the tool anywhere else in the inventory with the highest battery charge. This allows using a specific tool for the minigame if one is preferred.

A tool without a battery or with a dead battery cannot be used.

To start the repair, drag the correct repair material onto the damaged limb just like in the base game.

Drag each patch plate onto the damage hole on the limb. The plate will snap into place. Afterward, drag the welding tool over the plate to begin welding it. Once the plate is fully welded, it will turn blue. Welding a plate uses some of the repair material and some of the battery on the tool. If the battery on the tool dies, the minigame will exit.

## Mod Compatibility

This mod should be compatible with other mods that add items that are not normally craftable.