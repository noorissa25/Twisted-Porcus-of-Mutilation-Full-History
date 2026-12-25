# Twisted Porcus of Mutilation

A first-person survival horror game made in Unity 6 (URP) by team **Magicians For Hire** for CS 6457 Video Game Design at Georgia Tech (Fall 2026).

## Overview
Twisted Porcus of Mutilation is a 3D horror game inspired by Resident Evil and 1980s/90s hospitals. You wake up alone in an abandoned hospital overrun by monsters created by Dr. Halloway, a surgeon fused with alien goo and pigs. Explore the hospital, find keys to unlock new areas, defeat three mini-bosses for the master keys to the auditorium, and face Dr. Halloway to get the Master Key and escape.

The game features over-the-shoulder gun combat, a drag-and-drop inventory, resource management (ammo and healing herbs), stealth, puzzles, distinct enemies and bosses, and a story told through notes, documents and phone calls.

## Start Scene
The start scene is **StartMenu.unity**. It shows the title screen and a Start Game button that takes the player into the opening level. The main game scene is **LockerRoom.unity**.

## How To Play
Explore the abandoned hospital to find keys that unlock new areas. Collect weapons, ammo and healing herbs to survive the creatures in the halls. Defeat the three mini-bosses to collect the keys to the auditorium, then defeat Dr. Halloway to take the Master Key and escape through the hospital exit.

### Controls

| Action | Keyboard / Mouse | Xbox Controller |
|---|---|---|
| Move | W A S D | Left Stick |
| Camera | Mouse | Right Stick |
| Run | Hold Left Shift | |
| Sneak (crouch) | Hold R | |
| Reload | Tap R | |
| Shoot | Left Click | Right Trigger |
| Pick up / open doors / read notes | E | A |
| Unlock a door with its key | K at the lock | |
| Inventory (pauses the game) | I (Esc to close) | Start |
| Pause menu | Esc or P | Start |
| Show / hide the controls screen | H | Select |

## Features

### Player and Combat
- Tank-style player movement with idle, walk and run animations for both armed and unarmed states
- Over-the-shoulder shooting with a shotgun and a revolver, each with its own fire rate, recoil and feel (configured with ScriptableObjects)
- Ammo pickups, reloading and an ammo HUD
- Health system with a health bar, and damage/armor modifiers for buffs and debuffs that vary by weapon and enemy type
- Healing herbs (red, green and blue), each with different healing buffs and debuffs
- Hit feedback on every shot: the enemy flashes red, blood or goo sprays where the bullet hit, a hurt sound plays and the upper body jolts back
- Keyboard and controller support

### Inventory and Items
- Drag-and-drop inventory for weapons and herbs, with equipping by dragging items into slots
- Key list that shows every key the player has picked up
- Proximity "[E] Interact" prompts and sparkle effects on weapons, keys, documents, herbs and ammo so they're easy to find
- The inventory draws on top of the quest box, prompts and dialogue while it's open

### Enemies
- A shared monster state machine used by every monster (patrol, chase, attack, death)
- **Pig monsters**: melee monsters that bite and punch, with state-driven sounds (grunts, squeals, growls, bites, hurt and death)
- **Hospital dwellers**: male and female NPC enemies that wander within a set radius, detect, chase, attack and search for the player
- **Anna Longenecker (the long neck pig)**: a pig demon that throws goop from its head, with a custom animator built from reused clips, a pose fix that keeps its curved neck, and a procedural death fall
- **Cafe Monster (cafeteria mini-boss)**: patrols, chases, picks up and throws tables at the player, and attacks up close; it follows the player out of the cafeteria when the door is open
- **Dr. Halloway (final boss)**: slashes with his blade and fires bolts at range, with an intro roar, a rage phase at half health, glowing attack warnings (yellow for a slash, blue for a shot) and a dramatic slow-motion death sequence
- Boss name banners and health bars, and item and key drops on death
- Projectile and melee attack systems that can be dodged

### Stealth and Noise
- A noise system: monsters hear sounds and react to them
- Broken glass that crunches louder the faster the player moves
- Physics props the player can push, which make noise when knocked over (running into them is louder than sneaking)
- A stealth-focused patient ward where taking the ward key triggers a pig ambush, with pigs climbing out of the floor

### Doors, Keys and Progression
- 21 doors throughout the hospital, with opening and closing animations, room name displays and creaking sounds
- Locked areas (Cafeteria, Bedroom, Locker Room, Office and Surgery Room) that need their matching keys, with chains and padlocks that disappear when unlocked
- A three-lock auditorium door that needs all three mini-boss keys
- A hospital exit that needs Dr. Halloway's Master Key, connected to the ending cutscene
- Typewriter-style notifications for key pickups, missing keys and unlocked doors

### Story, Quests and Dialogue
- Phone conversations with Paul: incoming calls with phone buzzing, typewriter dialogue that can be fast-forwarded, and calls triggered by story events and monster deaths
- A quest objective system with 23 objectives that guide the player through the hospital, updated by location triggers, key pickups, documents and monster deaths
- Narrative documents, letters, medical records and patient charts placed throughout the hospital that tell the story and give hints about weapons, keys and rooms

### Puzzles
- A sliding-tile puzzle on an inspectable puzzle chest in the kitchen/pantry that unlocks the Cafeteria Key

### Level Design and Atmosphere
- The main hospital level (LockerRoom.unity) built on the Abandoned Asylum environment, with a NavMesh so monsters can navigate it
- A 2nd floor patient ward designed as a stealth room
- Horror decoration: dead pigs, hanging bodies, fire effects, candles and flickering lights
- Jump scares: a hanging body that drops when the player gets close, a TV that bursts into static when the revolver is picked up, and a shotgun pickup that turns a "dead" body into a live monster
- Post-processing for an eerie atmosphere, and invisible boundaries so players can't get stuck behind doors

### UI and Menus
- Start menu with custom title art
- Interactive tutorial scene with QTE-style prompts for movement, camera, picking up weapons, aiming, reloading and shooting
- Pause menu with a map screen and an options menu for music volume and brightness
- Controls screen (H) and one-time control hints the first time they're needed
- Game Over screen with "YOU DIED", Try Again, Main Menu and Quit buttons
- Minimap

### Cutscenes and Audio
- Opening and ending cutscenes with voiceover, and a hold-Escape option to skip the intro
- Music in every scene
- 3D sound effects for footsteps, weapons, doors, chains, monsters, glass, props, the phone, the TV and jump scares

## Scripts

| Script | What it does |
|---|---|
| AmmoSystem.cs | Ammo pickups and ammo counts |
| AutomaticDoor.cs | Doors with open/close animations, interaction prompts, locked doors, room names and creaking audio |
| BedroomMonsterTracker.cs | Tracks defeated bedroom monsters and starts Paul's call when they're all dead |
| BossDeathSequence.cs | Dr. Halloway's slow-motion death: freeze, scream, glow burnout and collapse |
| BossFightCues.cs | Dr. Halloway's roars and glowing attack warnings |
| BossNameBanner.cs | Floating boss name banner |
| CafeMonsterAI.cs | Cafe Monster AI: patrol, chase, table throwing, melee and death |
| CafeMonsterAudio.cs | Cafe Monster spatial audio with randomized timing and pitch |
| CafeMonsterTrigger.cs | Changes the Cafe Monster's behavior when the player enters or leaves the cafeteria |
| CafeTableDamage.cs | Damage from thrown tables |
| CafeteriaNavMeshLinkController.cs | Lets the Cafe Monster through the cafeteria doorway only when the door is open |
| CandleFlicker.cs | Flickering candle light |
| ControlHints.cs | One-time tips for equipping, shooting, reloading and unlocking doors |
| ControlsScreen.cs | Full-screen list of controls (H) |
| DamageInfo.cs | Details of a single hit |
| DeathFall.cs | Procedural fall-over death for monsters |
| DebugClickToDamage.cs / DebugFlyCamera.cs | Testing tools for damage and flying through the level |
| DoorLockSystem.cs | Key-locked doors with chains and padlocks, including multiple locks per door |
| DrHallowayAI.cs | Final boss AI: blade slashes, ranged bolts and a faster rage phase |
| DropOnDeath.cs | Drops an item when something dies |
| EnemyHitFeedback.cs | Red flash, blood/goo spray, hurt sound and hit jolt when an enemy is shot |
| EquipmentController.cs | Shows the equipped weapon or item in the game |
| FinalBossAI.cs | Earlier final boss AI (later replaced by DrHallowayAI) |
| FinalBossDoorController.cs | Three-lock auditorium door |
| GameOverScreen.cs | Game Over screen |
| GlassShards.cs | Glass that crunches louder at higher speed |
| GoopMonsterAI.cs | Monster that throws goop balls |
| GunConfig.cs | Weapon settings (ScriptableObject) |
| GunInteract.cs | Gun pickups |
| HangingBodyDrop.cs | Hanging body jump scare |
| Health.cs / IDamageable.cs | Health and the shared interface for anything that can be damaged |
| HerbSystem.cs / HerbType.cs | Herb types and their buffs and debuffs |
| HospitalDwellerAI.cs | Hospital dweller AI: wander, detect, chase, attack and search |
| HospitalExit.cs | Final exit that needs the Master Key |
| InputManager.cs | Keyboard and controller input states |
| InteractNotification.cs | Proximity interaction prompts |
| InventoryOnTop.cs | Keeps the inventory above other UI while it's open |
| ItemInteract.cs | Detects nearby items to pick up |
| KeyInventoryUI.cs | List of collected keys |
| KeyPickup.cs | Key pickups with prompts and notifications |
| KeyPickupNotificationUI.cs | Early key pickup notification (replaced by NotificationUI) |
| LimitCamera.cs | Limits the minimap camera's area |
| ListBagView.cs | Inventory initialization |
| LongNeckPoseFix.cs | Keeps the long neck pig's curved neck during animations |
| MeleeAttack.cs | Dodgeable close-range attacks |
| MonsterAI.cs | Shared monster state machine |
| NoiseSystem.cs | Sound events that monsters can hear |
| NoisyProp.cs | Props that make noise when hit or knocked over |
| NotificationUI.cs | Typewriter-style notifications |
| PatientChart.cs | Readable patient notes |
| PauseMenu.cs | Pause menu, map and options |
| PaulDialogue.cs | Paul's phone calls and dialogue |
| PigAmbush.cs | Pig ambush when the ward key is taken |
| PigMonsterAI.cs | Melee pig monster |
| PigMonsterAudio.cs | Pig monster sounds |
| PlayerControl.cs | Player movement, camera, input, shooting, reloading, inventory and interactions |
| PlayerHealth.cs | Player health and health bar |
| PlayerStats.cs | Damage and armor modifiers |
| Projectile.cs / ProjectileThrower.cs | Projectiles and aimed throwing |
| PropPusher.cs | Lets the player push physics props |
| PuzzleChestInspection.cs / PuzzleChestRotation.cs | Inspecting and rotating the puzzle chest |
| QTEvent.cs | Tutorial prompts |
| QuestManager.cs / QuestTrigger.cs / QuestObjectiveEvent.cs | Quest objectives and what updates them |
| ShotgunAmbush.cs | Monster ambush when the shotgun is picked up |
| SkipIntro.cs | Hold Escape to skip the intro |
| SlidingTilePuzzle.cs | Sliding-tile puzzle |
| StartGame.cs | Start menu and scene transitions |
| TVGunTrigger.cs / TVStaticEffect.cs | TV static jump scare |
| VolumeSettings.cs | Music volume slider |

## Asset References

**Abandoned Asylum**

- https://assetstore.unity.com/packages/3d/environments/urban/abandoned-asylum-49137

**Models**

- Pig Monsters: https://assetstore.unity.com/packages/3d/characters/creatures/creep-horror-creature-244853
- Goop Monster (Long Neck Pig): This work is based on "Pig Demon" (https://sketchfab.com/3d-models/pig-demon-bba636efaee04b3ea988b2ae4487cfc1) by Lexinator117 (https://sketchfab.com/Lexinator117) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- Dr. Halloway: https://assetstore.unity.com/packages/3d/characters/creatures/cyber-monsters-2-161380
- Hospital Dwellers: https://assetstore.unity.com/packages/3d/characters/humanoids/zombie-30232
- Player (Plague Doctor): "Plague Doctor - Bone Mask & Warding Cane" (https://skfb.ly/pLOwE) by Pigcraft is licensed under Creative Commons Attribution (http://creativecommons.org/licenses/by/4.0/).
- NPC: https://assetstore.unity.com/packages/3d/characters/humanoids/humans/npc-casual-set-00-326131
- Cafe Monster: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab
- Pig Head: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab
- Dead body Material: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab
- Dead pig: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab
- Dead bodies and hanging bodies: Deadbody 3D Lite | 3D Characters | Unity Asset Store

**Item Models**

- Key: This work is based on "Old Rusty Key" (https://sketchfab.com/3d-models/old-rusty-key-8a43dbbd400740a886cc58d0831edc2c) by James Gorman (https://sketchfab.com/gormangallery) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- Chains: This work is based on "Rusty Chains" (https://sketchfab.com/3d-models/rusty-chains-be9648f8e0324bbd967c10b44007bee1) by amanda_98 (https://sketchfab.com/amanda_98) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- PadLock: This work is based on "Rusty Steel Door Lock" (https://sketchfab.com/3d-models/rusty-steel-door-lock-a36ce37e97c843a78a48b08adbf322e8) by Incg5764 (https://sketchfab.com/incg5764) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- Healing Herbs: https://assetstore.unity.com/packages/3d/props/retro-psx-horror-healing-item-pack-icon-lowpoly-251611
- Weapons: https://assetstore.unity.com/packages/3d/props/weapons/m1911-hd-101318
- Guns: https://assetstore.unity.com/packages/3d/props/guns/guns-pack-low-poly-guns-collection-192553
- Puzzle box: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab
- CandleStick: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab

**Lighting**

- https://assetstore.unity.com/packages/tools/level-design/light-master-light-animation-212801

**Tools**

- Healthbar: https://assetstore.unity.com/packages/tools/gui/microbar-animated-health-bar-framework-239154
- Inventory: https://assetstore.unity.com/packages/tools/gui/inventory-framework-free-283656
- Crosshair: https://assetstore.unity.com/packages/2d/gui/icons/too-many-crosshairs-126069

**Audio**

- Footsteps: https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879
- Weapon Sounds: https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474
- Music: Atmospheric Horror Music by Evan Moxie Kitchener
- Chain Sound Asset: https://pixabay.com/sound-effects/search/chain/
- Door Creaking Asset: https://pixabay.com/sound-effects/search/creaking%20door/
- TV Static: https://pixabay.com/sound-effects/technology-cheap-tv-staticmp3-14523/
- Body drop: https://pixabay.com/sound-effects/film-special-effects-body-hit-ground-250958/
- Cafe Monster general noise: https://pixabay.com/sound-effects/nature-pig-grunt-scream-sow-farm-animal-barnyard-creature-vocalizations-429777/
- Cafe Monster Death: https://pixabay.com/sound-effects/film-special-effects-pig-squeal-horror-229155/
- Cafe Monster Hurt: https://pixabay.com/sound-effects/horror-monster-shriek-100292/
- Phone vibration: https://pixabay.com/sound-effects/technology-mobile-phone-vibration-77849/
- Body Sinking noise: https://pixabay.com/sound-effects/people-stomach-gurgle-1-75206/
- HospitalDoor sound: https://pixabay.com/sound-effects/household-trying-to-open-a-locked-door-104302/

**Decoration**

- Fire: Free Fire VFX - URP | Fire & Explosions | Unity Asset Store
