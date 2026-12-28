# NoSeedSpots_For-Stardew-Valley
A simple mod for Stardew Valley that allows the player to control the frequency of seed spots appearing on the map.

Have you no interest in the new seed spot mechanic introduced in 1.6? Do you like finding seasonal seeds, but maybe not that many? Look no further! I have just the thing for you.

Idea credits from StardewSweetheart on Github.

Note: This mod has just been released, please consider checking under "Possible issues" on the mod page for things I need help testing out!

## REQUIREMENTS
 - SMAPI 
 - (Optional but recommended) Generic Mod Config Menu

## INSTALLATION
 1. Install the latest version of SMAPI.
 2. Unzip the mod folder into Stardew Valley/Mods.
 3. (Optional) Install the latest version of the Generic Mod Config Menu﻿.
 4. Run the game using SMAPI.

## FEATURES
 - Replaces generated seed spots with artifact spots in any map according to an user-defined spawn chance (default 0 for no seed spots ever).
- The host checks existing spots at day start, even on maps nobody has visited, and checks new spots reported by SMAPI during the day. Changing the chance affects only spots that haven't been processed yet.
- Retained spots are marked on the object itself, so revisiting a map won't reroll them. When upgrading, matching spots from the old tracking list are marked automatically. The next normal save replaces the old list with these markers.


## KNOWN ISSUES
 - While data is persistent throughout the day and between day saves, closing the game without saving and loading it again means rerolling the seed spot spawn chances. This is because, while the vanilla game generates map objects for the next day when you save the game, my mod checks for those objects on save load. I might consider changing this someday, but I don't see a scenario where you would reload your game to get different spawns vs just tweaking the spawn chances so idk


## CREDITS
Mod developed by Nicoconot on Nexus.\
Any issues or suggestions, feel free to contact me using the Nexus messaging system.
