# Freedom Planet 2 Debug Shenanigans

A small mod made to aid with debugging various elements for Freedom Planet 2. This is designed as a tool for developers, rather than something for the average player. Having the BepInEx console enabled is heavily recommended.

## Features

### Screen Size

A customisable configuration option to force the game to a specific window size. By default this option is disabled, with a width of 1600 and a height of 900. Enabling/changing this option is done in the mod's BepInEx configuration file.

Initially added because I like to use a 900p window, which the game doesn't have a setting for (as its not an integer scale). The game also resets its size to the one specified in the game's options menu on load, which irritated me.

### Crystal Manipulation

When in a stage, holding Left Control then holding either Left or Right on the keyboard will decrease or increase the amount of Crystal Shards the player has. Initially added to make debugging Super forms in my Sonic mod easier.

### Checkpoint Warping

When in a stage, holding Left ALT then pressing Left or Right on the keyboard will cycle between checkpoints in the stage, warping the player between them.

### Free Movement Mode

When in a stage, pressing F2 (F1 is skipped due to it being the button used by the Configuration Manager that Freedom Manager automatically installs) will put the player into a Free Movement Mode. In this state, the movement controls will fly the player around, passing through objects and terrain. Holding the Jump button will increase the flight speed, while holding the Attack button will decrease the flight speed.

Pressing F2 again disables this state.

### Instant Kill Attacks

When in a stage, pressing F3 will toggle a One Hit KO mode, forcing every attack the player does to do 2424 points of damage.

### God Mode

When in a stage, pressing F4 will toggle God Mode, simply setting the player's invincibility timer to 2424 every frame.