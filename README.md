# Twisted Porcus 

## Overview

## Start Scene

## How To Play

## Technology Requirements

## Known Problem Areas

## Manifest

### Ishmael 

### Monia 
**Scripts**
- AutomaticDoor.cs - proximity-based automatic door system using Unity Animator; supports locked doors, opening and closing animations, and door creaking audio
- DoorLockSystem.cs - manages five key-locked doors (Cafeteria, Bedroom, Locker Room, Office, Surgery Room), checks required keys, removes chains and padlocks after unlocking, and handles lock interaction prompts and chain rattling audio.
- NotificationUI.cs - reusable typewriter notification system for key pcikups, missing keys, and sucessful door unlocking
- InteractionNotification.cs - modified the existing key-pickup script to integrate interaction prompts based on player proximity
- KeyPickupNotificationUI.cs - an early notification system prototype that displays a message for 3 seconds after a key is collected; later replaced by the reusuable typewriter-style NotificationUI.cs system
- KeyPickup.cs - extended the existing key-pickup system to support "[E] Interact" proximity prompts and key collection notifcations. 
- PlayerControl.cs - fixed NullReferenceException errors cause by accessing gamepad controls when no controller was connected; added null checks for inventory, reloading, interaction, shooting, and camera controls so keyboard and mouse input works without requiring a connected gamepad. Made modifications during the eariler door implementation work.

**Level design - Hospital doors and key interactions (LockerRoom.unity)**
- implemented automatic single and double doors throughout the hospital (21 doors and all levels of the scene) 
- Configured five locked areas requiring corresponding collectible keys
- Added chains and padlocks that disappear when doors are unlocked
- Added "[E] Interact" prompts for collectible keys and "[K] Interact" prompts for locked doors
- Integrated typewriter notifcations for key collection, missing keys, and successful unlocking
- Configured door triggers, colliders, animations, and Inspector references throughout the scene

**Animations and Animator controllers**
- Created automatic door opening, closing, and idle animations
- Confugured Animator state transitions for proximity-based door behavior
- Created and modified door Animator controllers, including DoubleDoorTest.controller and Door.controller

**Audio**
- Sourced and integrated chain rattling sound effects for locked door interactions
- Sourced and integrated door creaking sound effects for automatic doors

**Prefabs and shared assests**
- DoubleDoorTest.prefab - reusable automatic double-door prefab
- DoubleMetalDoors.prefab - double-door prefav used during door implementation
- SingleDoor_Automatic.prefab - reusable automatic single door prefab
- CafeKeyInteractionCanvas.prefab -reusable world-space interaction prompt UI
- Modified door placements and configurations in LockerRoom.unity and the Asylum enviroment. 

### Yash 
**Scripts**
- Combat/DamageInfo.cs - holds all of the details of a single hit. Like how much damage it does, where it landed, which direction, and who caused it.
- Combat/Health.cs - Interface class for anything that can be hurt, so weapons and monsters can damage things without explicitly knowing what they are hitting
- Combat/IDamageable.cs - A class for the hit points for monsters. Includes events for when they take damage, change health, or die.
- Combat/MeleeAttack.cs - Reusable class for close range hits that only connects if the target is still in range and in front of the attacker when it lands so that the player can dodge it.
- Combat/Projectile.cs - A class to enable projectiles damaging what it hits. It spawns an impact effect.
- Combat/ProjectileThrower.cs - A class to spawn and aim projectiles in an arm that lands on the target and checks for a clear shot and a cooldown before firing again.
- DebugTools/DebugClickToDamage.cs - A test tool we used early on to make sure the damage interface class works as intended.
- DebugTools/DebugFlyCamera.cs - A test tool we used early on to fly through the rendered map to move around the level.
- Enemies/MonsterAI.cs - A state machine class that is used and shared by every monster.
- Enemies/GoopMonster/GoopMonsterAI.cs - Monster that throws goop balls at the player.
- Enemies/PigMonster/PigMonsterAI.cs - A melee monster that bites or punches.
- Enemies/FinalBoss/FinalBossAI.cs - The AI for the final boss. This class was used originally but sort of replaced by DrHallowayAI.
- Enemies/FinalBoss/DrHallowayAI.cs - The final boss who slashes his blade and shoots bolts at range. When at low health it speeds up.
- Enemies/FinalBoss/BossNameBanner.cs - Floating red banner above the boss to signify that he is the boss.
- Items/DropOnDeath.cs - Spawns at item when its object dies.
- Items/KeyPickup.cs - A spinning, bobbing key that the player picks up by walking into it.
- Systems/NoiseSystem.cs - A sound system class that uses a design pattern where any object that interacts with sound can register to the interface and determine if that object cares about the sound that was made.

**Level design**
- Created LockerRoom.unity, which became the main game scene.
- Used NavMesh for the asylum asset so that the monsters can find paths through the map
- Placed the goop monster and final boss
- Added the death screen
### Aditi
**Scripts**
- HospitalDwellerAI.cs –  Monster that moves slowly around the hospital and attacks the player when they come into view.
- StartGame.cs - Initializes the start menu for the Game.

**Level design**
- Created StartMenu.unity, which became the start game scene.
- Placed the hospital dweller and developed the animations as well as movements for it that occur within a strict radius

### Noor 
**Scripts**
- NoisyProp.cs – props make noise when hit or knocked over; harder hits are heard farther away and alert monsters through the NoiseSystem
- PropPusher.cs – the player pushes physics props by walking into them; running into noisy props is louder than sneaking into them
- GlassShards.cs – broken glass floor that crunches; noise radius scales with player speed (running is loud, sneaking is quiet)
- PatientChart.cs – readable patient notes with a shared reading panel (E to read, pauses the game, only one open at a time)
- PigAmbush.cs – taking the ward key makes hidden pigs climb out of the floor and hunt the player
- PigMonsterAudio.cs – state-driven pig sounds (wandering grunts, spotted squeal, chase growls, bite, hurt, death, emerge)

**Level design – 2nd floor patient ward (PatientRooms.prefab, placed in LockerRoom)**
- Designed the ward as a stealth room: glass at the entrance and crates in the walkway punish rushing, ward pigs only see 6 m so sneaking works
- Wrote the 3 patient chart notes that tell the Surgeon's pig-experiment story and warn the player about the key
- Key tradeoff: the ward key sits on the last bed, and taking it triggers the pig ambush

**Audio**
- Sourced and set up 11 sound effects (pig sounds, crate impact, glass crunch, paper) as 3D audio

**Shared prefab changes**
- Player.prefab: added PropPusher
- PigMonster.prefab: added PigMonsterAudio so every pig in the game has sounds
