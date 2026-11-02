# Twisted Porcus of Mutilation

## Overview
 Twisted Porcus of Mutilation is 3D horror game that explores 3D game design and implementation. Our team was inspired by several horror games and settings such as Resident Evil and 1980s/90s hospitals. The game features over shoulder gun combat, an organized inventory system, resource management, challenging enemies and thoughtful level design. 

## Start Scene
In our porject, the start scene file is called "StartMenu.unity". This scene contains the title of our game, alongside a "start game" button to advance the player to the opening level of the game. 

## How To Play
In Twisted Porcus of Mutilation, the player's main goal is to explorer the Abandoned Hospital for keys to unlock new areas to gain access to the final boss. The final boss holds the Master Key, a special item that allows the player to escape the hospital. Throughout their survival adventure, the player will need to find weapons and healing herbs wot fend themseleves from the creatures lurking the hospital. 

### Controls

| Action | Keyboard | Xbox |
|---|---|---|
| Move | WASD | Left Stick |
| Camera | Mouse | Right Stick | 
| Interact | E | A | 
| Open Doors | K | ----- | 
| Pause/Open Inventory | P | Start | 

## Observation of Technology Requirements

## Known Problem Areas
- Current title screen is a placeholder and needs to be changed after the alpha
- Player character animations need to be polished, as the player t-poses while holding a weapon
- The inventory screen does not have a proper resume and quit game buttons 
- Level is not fully fleshed out 
- Elevator game object does not currently move
- Game controller (Xbox, PS4, etc.) need to be able to navigate the menus effectively 
- Difficulty balancing
- Lack of music

## Manifest

### Ishmael
**Scripts**
- PlayerController.cs -
- EquipmentController.cs -
- PlayerHealth.cs -
- PlayerStats.cs -
- HerbSystem.cs - 
- HerbType.cs - 
- ItemInteract.cs - 
- ListBagView.cs - 
- GunConfig.cs - 
- GunInteract.cs - 

**Technical Design**
- Designed the overall feel for the player's movement in the game, priotizing a tank-like approach to the movement 
- Implemented distinction amongst how each weapon in the game plays
- Configured and implemented a drag and drop inventory system while using a pre-made asset as the basis
- Designed the efects for each healing item provides for the player 
- Configured post-porcessing components and settings to develop an eerie atmosphere
- Developed the system for the player to pick up weapons and healing items


**Animations and Animator Controllers**
- Configured the player's Animator for animation states of idle, walk, run based on whether the player is armed or unarmed 

**Audio**
- Sourced and integrated sfx for player's movement with the involement of footsteps
- Sourced and implemented distinct sfx for the weapons present in the game

**Prefabs and Shared Assets**  
- Player.prefab - reusable player gameObject equipped with appropriate component settings
- Canvas.prefab - reusable gameplay canvas containing the major UI elements and screens such as the health bar, reticle and inventory
- Herb_RedPot_Variant.prefab - reusable red healing herb object with its special healing buffs and debuffs
- Herb_BluePot_Variant.prefab - reusable blue healing herb object with its special healing buffs and debuffs
- Herb_GreenPot_Variant.prefab - reusable green healing herb object with its special healing buffs and debuffs
- Gun_Root.prefab - the source of where the weapons will be transformed in relative to the player
- Weapon.prefab - reusbale shotgun game object for the player to pick up, store and equip in their inventory 
- Revolver.prefab - reusbale revolver game object for the player to pick up, store and equip in their inventory

### Monia 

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

## Asset References