# Twisted Porcus of Mutilation

## Overview
 Twisted Porcus of Mutilation is 3D horror game that explores 3D game design and implementation. Our team was inspired by several horror games and settings such as Resident Evil and 1980s/90s hospitals. The game features over shoulder gun combat, an organized inventory system, resource management, challenging enemies and thoughtful level design. 

## Start Scene
In our project, the start scene file is called "StartMenu.unity". This scene contains the title of our game, alongside a "start game" button to advance the player to the opening level of the game. 

## How To Play
In Twisted Porcus of Mutilation, the player's main goal is to explorer the Abandoned Hospital for keys to unlock new areas to gain access to the final boss. The final boss holds the Master Key, a special item that allows the player to escape the hospital. Throughout their survival adventure, the player will need to find weapons and healing herbs wot fend themseleves from the creatures lurking the hospital. 

### Controls

| Action | Keyboard | Xbox |
|---|---|---|
| Move | WASD | Left Stick |
| Camera | Mouse | Right Stick | 
| Interact | E | A | 
| Fire Gun | Left Click | Right Trigger |
| Open Doors | K | N/A | 
| Pause | P | Start |
| Open Inventory | I | Start |

## Observation of Technology Requirements
- Start Menu: Observe the start screen and the start button which allows the user to transition into the game.
- Player Ability: Player's functionality when moving, running, or walking throughout the hospital when armed/unarmed.
- Weapons: Examine the capability to pickup weapons and shoot as well as reload them.
- Doors and Keys: Observe different rooms in the hospital such as the cafeteria or the office to see automatic doors, key collection, and unlocking animations.
- Enemies: Explore the hospital to see various monsters such as pig monsters, goop monsters, and hospital dwellers that have the ability to chase as well as attack the player.
- Gaming Interface: Observe the health bar, inventory, and messages throughout the game.
- Audio effects: Examine the sounds of the player's footsteps, weapons, and the doors creaking.
  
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
- PlayerController.cs - manages the player's core gameplay functionality, including movement, camera controls, keyboard and gamepad input, weapon handling, shooting, reloading, inventory management, and object interactions.
- EquipmentController.cs - manages the items/weapons the player equips in their inventory and updates the game scene with the respective item/weapon equipped. 
- PlayerHealth.cs - management system that keeps track of the player's health and updates the UI to correspond with the damage that has been taken
- PlayerStats.cs - a damage and armor modifier script supports buffs and debuffs to the player's damage output (varies with weapon type) and damage inflicted on the player (varies with enemy type)
- HerbSystem.cs - a stats bank to hold the appropriate buffs and debuffs associated with each herb type
- HerbType.cs - defines the available herb types through an enumeration: None, Red, Green and Blue. 
- ItemInteract.cs - management system that detects when the player is in range of an interactable item in the game scene.
- ListBagView.cs - modified the inventory initialization process by adding an Initialize() method to ensure the ListBag is properly initialized when the inventory UI is inactive, and updated PlayerControl.Start() to initialize the inventory panel while keeping it hidden and non-interactable using a CanvasGroup.
- GunConfig.cs - defines a ScriptableObject that stores configuarable attributes belonging to the weapon, such as name, type, base firing rate, shot recoil, continous firing, override level and the reticle sprite. 
- GunInteract.cs - inherits from the ItemInteract class and specifies for gun objects the player is within range.


**Technical Design**
- Designed the overall feel for the player's movement in the game, priotizing a tank-like approach to the movement 
- Implemented distinction amongst how each weapon in the game plays
- Configured and implemented a drag and drop inventory system while using a pre-made asset as the basis
- Designed the efects for each healing item provides for the player 
- Configured post-processing components and settings to develop an eerie atmosphere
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
- UI/KeyInventoryUI.cs - A "Keys" box that shows with the inventory and lists every key the player has picked up.
- UI/SkipIntro.cs - Holding Escape for 3 seconds skips the intro video and goes straight to the game.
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

**Prefabs and Shared Assets**
- HospitalDweller.prefab: added the dweller monster

### Noor 
**Scripts**
- NoisyProp.cs – props make noise when hit or knocked over; harder hits are heard farther away and alert monsters through the NoiseSystem
- PropPusher.cs – the player pushes physics props by walking into them; running into noisy props is louder than sneaking into them
- GlassShards.cs – broken glass floor that crunches; noise radius scales with player speed (running is loud, sneaking is quiet)
- PatientChart.cs – readable patient notes with a shared reading panel (E to read, pauses the game, only one open at a time)
- PigAmbush.cs – taking the ward key makes hidden pigs climb out of the floor and hunt the player
- PigMonsterAudio.cs – state-driven pig sounds (wandering grunts, spotted squeal, chase growls, bite, hurt, death, emerge)
- LongNeckPoseFix.cs – keeps the long neck pig's curved neck while it plays borrowed humanoid animations (restores the neck/head bones every frame after the Animator runs)
- EnemyHitFeedback.cs – hit feedback on every shot that lands: the enemy flashes red, blood/goo sprays where the bullet hit, a hurt sound plays, and the upper body jolts back without stopping the enemy (on the pigs, long neck pig and boss)
- BossFightCues.cs – Dr. Halloway's roars and attack warnings: he leans back, shakes, glows and roars when he first sees the player and again when he enrages at half health, and his armour glows (yellow = slash, blue = shot) with a grunt right before each attack
- ControlsScreen.cs – press H (or Select on a controller) for a full-screen list of every control; pauses the game while open, and a "Press H for controls" reminder stays in the top right corner the whole game (answers the Alpha feedback "How do you open the inventory? What button does what?")
- ControlHints.cs – one-time tips the first time the player needs them: how to equip a gun or herb (I, then drag it into the slot), how to shoot and reload once a gun is equipped, and how to unlock a door with a key (K)
- DeathFall.cs – the long neck pig clearly falls over when it dies (playtesters couldn't tell it was dead until it sank into the floor): the body stiffens, tips over away from the killing shot (slow lean, then it drops), and hits the floor with a thud and a small bounce. Works on any monster
- BossDeathSequence.cs – Dr. Halloway's dramatic death: he freezes, shakes and screams while his armour flares white-hot and the game drops into slow motion, then his glow burns out and he collapses with a heavy thud. If his death clip leaves him standing, he topples over in code so he always ends up on the floor
- GameOverScreen.cs – a new Game Over screen that matches the start screen (replaces the plain black panel): the title art fades in with a dark red tint, "YOU DIED" settles into place, a sting plays, and Try Again / Main Menu / Quit buttons appear after a short delay so a panicked click doesn't restart by accident. Built in code on the Player; PlayerHealth still decides when it shows
- PauseMenu.cs and ControlsScreen.cs (small changes): they don't open on top of the Game Over screen, so they can't unpause the game while the player is dead
- InventoryOnTop.cs – while the inventory is open, its canvas draws above the quest objective box, door/notification prompts and Paul's dialogue (they used to show over it), then goes back to normal when it closes

**Goop monster → long neck pig**
- Swapped the goop monster's model to the Pig Demon (set up as a Humanoid rig, material and textures)
- LongNeckPig.controller: built the animator by reusing zombie/Mixamo clips (idle, walk, run, throw, hit, death) with the same states and parameters GoopMonsterAI expects
- Moved the goop ThrowPoint onto the pig's head so goop comes out of its head
- Added PigMonsterAudio to the goop monster so it uses the pig sounds
- Death animation: replaced its borrowed "falling back" clip (which didn't read on the pig's body) with a procedural fall (DeathFall)
- Named it "Anna Longenecker" on its health bar

**Final boss (Dr. Halloway) – addressing the Alpha feedback ("died so fast", "needs feedback when shooting", "meaningful behavioral differences")**
- DrHallowayAI.cs (changes): intro roar (no attacks for 2.5 s the first time he sees the player), rage roar at half health before he speeds up, and a 0.5 s warning before every slash/shot so attacks can be dodged
- Lowered his damage (slash 30 → 20, shot 15 → 10) so the player survives long enough to fight back
- Boss animations: the intro roar, rage roar and hit reactions are procedural animations (BossFightCues and EnemyHitFeedback move his spine bone in code after the Animator runs, layered on top of his idle/attack clips), since the boss model has no roar or hit clip. If a "Roar" state is added to his animator later, it plays instead automatically
- Added EnemyHitFeedback and BossFightCues to DrHalloway.prefab
- Death animation: a dramatic, procedural death sequence (BossDeathSequence) so the player knows they beat him, instead of the instant collapse clip

**Level design – 2nd floor patient ward (PatientRooms.prefab, placed in LockerRoom)**
- Designed the ward as a stealth room: glass at the entrance and crates in the walkway punish rushing, ward pigs only see 6 m so sneaking works
- Wrote the 3 patient chart notes that tell the Surgeon's pig-experiment story and warn the player about the key
- Key tradeoff: the ward key sits on the last bed, and taking it triggers the pig ambush

**Audio**
- Sourced and set up 11 sound effects (pig sounds, crate impact, glass crunch, paper) as 3D audio

**Shared prefab changes**
- Player.prefab: added PropPusher
- PigMonster.prefab: added PigMonsterAudio so every pig in the game has sounds
- PigMonster, GoopMonster and DrHalloway prefabs: added EnemyHitFeedback
- Weapon.prefab and Revolver.prefab: bigger pickup zone (about 0.5 m → 1.25 m) so guns are easier to grab
- Player.prefab: added ControlsScreen and ControlHints (built in code, so no scene setup needed)
- GoopMonster.prefab: added DeathFall (with thud sounds)
- DrHalloway.prefab: added BossDeathSequence (with scream and thud sounds)
- Player.prefab: added GameOverScreen (uses the start screen's title art and a scream sting)
- Player.prefab: added InventoryOnTop

## Asset References

**Abandoned Asylum**
- https://assetstore.unity.com/packages/3d/environments/urban/abandoned-asylum-49137

**Models**
- Pig Monsters: https://assetstore.unity.com/packages/3d/characters/creatures/creep-horror-creature-244853
- Goop Monster (Long Neck Pig): This work is based on "Pig Demon" (https://sketchfab.com/3d-models/pig-demon-bba636efaee04b3ea988b2ae4487cfc1) by Lexinator117 (https://sketchfab.com/Lexinator117) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- Dr.Halloway: https://assetstore.unity.com/packages/3d/characters/creatures/cyber-monsters-2-161380
- HospitalDwellers: https://assetstore.unity.com/packages/3d/characters/humanoids/zombie-30232 
- Player:
- Plague Doctor: "Plague Doctor - Bone Mask & Warding Cane" (https://skfb.ly/pLOwE) by Pigcraft is licensed under Creative Commons Attribution (http://creativecommons.org/licenses/by/4.0/).

**Item Models**
- Key: This work is based on "Old Rusty Key" (https://sketchfab.com/3d-models/old-rusty-key-8a43dbbd400740a886cc58d0831edc2c) by James Gorman (https://sketchfab.com/gormangallery) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- Chains: This work is based on "Rusty Chains" (https://sketchfab.com/3d-models/rusty-chains-be9648f8e0324bbd967c10b44007bee1) by amanda_98 (https://sketchfab.com/amanda_98) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- PadLock: This work is based on "Rusty Steel Door Lock" (https://sketchfab.com/3d-models/rusty-steel-door-lock-a36ce37e97c843a78a48b08adbf322e8) by Incg5764 (https://sketchfab.com/incg5764) licensed under CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/)
- Healing Herbs: https://assetstore.unity.com/packages/3d/props/retro-psx-horror-healing-item-pack-icon-lowpoly-251611
- Weapons: https://assetstore.unity.com/packages/3d/props/weapons/m1911-hd-101318
- Guns: https://assetstore.unity.com/packages/3d/props/guns/guns-pack-low-poly-guns-collection-192553

**Lighting**
- https://assetstore.unity.com/packages/tools/level-design/light-master-light-animation-212801

**Tools**
- Healthbar: https://assetstore.unity.com/packages/tools/gui/microbar-animated-health-bar-framework-239154
- Inventory: https://assetstore.unity.com/packages/tools/gui/inventory-framework-free-283656
- Crosshair: https://assetstore.unity.com/packages/2d/gui/icons/too-many-crosshairs-126069

**Audio**
- Footsteps: https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879
- Weapon Sounds: https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474
- Chain Sound Asset: https://pixabay.com/sound-effects/search/chain/
- Door Creaking Asset: https://pixabay.com/sound-effects/search/creaking%20door/

