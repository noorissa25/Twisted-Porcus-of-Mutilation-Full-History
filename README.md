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
- InputManager.cs - defines the input states for the controller and keyboard
- LimitCamera.cs - limits the area that seen on the minimap camera
- AmmoSystem.cs - manages the ammo interaction and functionality
- VolumeSettings.cs - created a slider system to adjust the volume of the music


**Technical Design**
- Designed the overall feel for the player's movement in the game, priotizing a tank-like approach to the movement 
- Implemented distinction amongst how each weapon in the game plays
- Configured and implemented a drag and drop inventory system while using a pre-made asset as the basis
- Designed the efects for each healing item provides for the player 
- Configured post-processing components and settings to develop an eerie atmosphere
- Developed the system for the player to pick up weapons and healing items
- Developed both the opening and ending cutscenes
- Added music in all scenes
- Created an options menu to change the music volume and brightness exposure


**Animations and Animator Controllers**
- Configured the player's Animator for animation states of idle, walk, run based on whether the player is armed or unarmed 

**Audio**
- Sourced and integrated sfx for player's movement with the involement of footsteps
- Sourced and implemented distinct sfx for the weapons present in the game
- Created voiceover for both cutscenes

**Prefabs and Shared Assets**  
- Player.prefab - reusable player gameObject equipped with appropriate component settings
- Canvas.prefab - reusable gameplay canvas containing the major UI elements and screens such as the health bar, reticle and inventory
- Herb_RedPot_Variant.prefab - reusable red healing herb object with its special healing buffs and debuffs
- Herb_BluePot_Variant.prefab - reusable blue healing herb object with its special healing buffs and debuffs
- Herb_GreenPot_Variant.prefab - reusable green healing herb object with its special healing buffs and debuffs
- Gun_Root.prefab - the source of where the weapons will be transformed in relative to the player
- Weapon.prefab - reusbale shotgun game object for the player to pick up, store and equip in their inventory 
- Revolver.prefab - reusbale revolver game object for the player to pick up, store and equip in their inventory
- Ammo.prefab - reusable ammo pickup object for the player to pick up and store ammo

### Monia

**Scripts**

- AutomaticDoor.cs – Developed a reusable proximity-based door system using Unity Animator. Initially supported automatic opening and closing, later modified to support manual "[E] Interact" controls, locked doors, room name displays, and door creaking audio.
- DoorLockSystem.cs – Manages key-locked doors, checks required keys, removes chains and padlocks after unlocking, and handles lock interaction prompts and chain rattling audio. Extended the system to support multiple independent locks on a single door.
- NotificationUI.cs – Developed a reusable typewriter-style notification system for key pickups, missing keys, and successful door unlocking.
- InteractNotification.cs – Modified the existing interaction notification system to integrate interaction prompts based on player proximity.
- KeyPickupNotificationUI.cs – Developed an early notification system prototype that displays a message for three seconds after a key is collected; later replaced by the reusable typewriter-style NotificationUI.cs system.
- KeyPickup.cs – Extended the existing key-pickup system to support "[E] Interact" proximity prompts and key collection notifications.
- PlayerControl.cs – Fixed NullReferenceException errors caused by accessing gamepad controls when no controller was connected. Added null checks for inventory, reloading, interaction, shooting, and camera controls. Modified player controls to prevent unwanted movement during puzzle inspection, paused gameplay, and phone conversations.
- SlidingTilePuzzle.cs – Developed the interactive sliding-tile puzzle, including tile movement, puzzle completion detection, and unlocking the puzzle chest after successful completion.
- PuzzleChestInspection.cs – Developed the puzzle chest inspection system, including entering and exiting inspection mode, puzzle camera interactions, chest opening, and access to the Cafeteria Key. Resolved shooting and crosshair visibility issues during puzzle interactions.
- PuzzleChestRotation.cs – Developed rotation controls for inspecting the puzzle chest.
- PauseMenu.cs – Modified the existing pause menu system to resolve conflicts between the Escape key and puzzle chest inspection.
- CandleFlicker.cs – Developed a flickering candlelight effect to enhance the hospital's horror atmosphere.
- CafeMonsterAI.cs – Developed the Cafeteria miniboss AI using Unity NavMeshAgent and reactive decision-making. Implemented patrolling, chasing, table retrieval, ranged table-throwing attacks, melee attacks, and death behavior. Added tracking of previously thrown tables, dynamic movement speed, and obstacle detection for melee attacks.
- CafeTableDamage.cs – Developed collision-based damage interactions for tables thrown by the Cafe Monster.
- CafeMonsterTrigger.cs – Developed a trigger-based activation system that detects when the player enters or exits the cafeteria and adjusts the monster's behavior accordingly.
- CafeteriaNavMeshLinkController.cs – Developed a dynamic NavMesh Link controller that enables or disables monster navigation through the cafeteria doorway based on the door's open or closed state.
- CafeMonsterAudio.cs – Developed a spatial audio system for the Cafe Monster, including randomized sound intervals, pitch variation, and death audio.
- FinalBossDoorController.cs – Developed a three-lock system requiring players to collect and use all three miniboss keys before accessing the final boss area.
- HospitalExit.cs – Developed the final hospital entrance interaction, requiring Dr. Halloway's Master Key to unlock the exit. Integrated locked-door audio, interaction prompts, notifications, and a UnityEvent for connecting the ending cutscene.
- PaulDialogue.cs – Developed Paul's phone conversation system, including incoming calls, typewriter-style dialogue, phone buzzing audio, player movement restrictions, dialogue fast-forwarding, and quest progression.
- BedroomMonsterTracker.cs – Developed a system that tracks defeated bedroom monsters and triggers Paul's phone conversation after all required monsters are defeated.
- QuestManager.cs – Developed a dynamic quest objective system containing 23 progressive objectives that guide players throughout the hospital.
- QuestTrigger.cs – Developed reusable location-based triggers that update the player's current objective when entering designated areas.
- QuestObjectiveEvent.cs – Developed an event-based objective progression system that integrates with key pickups, document interactions, and gameplay events.
- ItemInteract.cs – Modified the existing item interaction system to disable item sparkle effects after successful item collection.
- ShotgunAmbush.cs – Developed an event-based ambush system that activates a hidden monster when the player collects the shotgun.
- HangingBodyDrop.cs – Implemented a proximity-triggered environmental jump scare that releases a hanging body using physics and plays a sound effect.
- TVStaticEffect.cs – Implemented procedurally generated, animated television static using dynamically updated textures.
- TVGunTrigger.cs – Implemented an event-driven system that activates the television static animation and audio when the player collects the revolver.

**Level Design – Hospital Environment and Gameplay (LockerRoom.unity)**

- Implemented automatic single and double doors throughout the hospital, including 21 doors across all levels of the scene.
- Configured five initial locked areas requiring corresponding collectible keys: Cafeteria, Bedroom, Locker Room, Office, and Surgery Room.
- Added chains and padlocks that disappear when doors are successfully unlocked.
- Added "[E] Interact" prompts for collectible keys and unlocked doors, and "[K] Interact" prompts for locked doors.
- Integrated typewriter notifications for key collection, missing keys, and successful unlocking.
- Configured door triggers, colliders, animations, and Inspector references throughout the scene.
- Modified door behavior from automatic proximity-based opening to manual player-controlled opening and closing.
- Added room name displays and physical room signage to improve navigation throughout the hospital.
- Designed and implemented the interactive sliding-tile puzzle and puzzle chest in the kitchen/pantry area.
- Configured puzzle cameras, inspection controls, UI elements, and key collection interactions.
- Decorated the kitchen with horror-themed environmental props, including dead pigs, hanging bodies, and animated fire effects.
- Added candles and flickering lighting effects throughout designated hospital areas.
- Customized and integrated the Cafe Monster model and rig using Blender and Unity.
- Configured the Cafe Monster's NavMeshAgent, colliders, attack ranges, patrol behavior, throwable tables, and animation references.
- Implemented environmental interactions that allow the Cafe Monster to retrieve and physically throw tables at the player.
- Configured the cafeteria entrance trigger and dynamic NavMesh Link to support monster pursuit outside the cafeteria.
- Integrated the existing boss name banner, health bar, enemy hit feedback, health, and key-drop systems with the Cafe Monster.
- Configured Cafe Monster death events to trigger animations, audio, key drops, and Paul's phone conversation.
- Configured three independent chains and padlocks for the Auditorium entrance, requiring all three miniboss keys before accessing the final boss.
- Implemented the final hospital entrance interaction requiring Dr. Halloway's Master Key to escape.
- Wrote and placed narrative documents, letters, medical records, and environmental clues throughout the hospital.
- Developed narrative content involving Dr. Halloway, Dr. Layze, Chef Danny Williams, hospital patients, and security personnel.
- Incorporated hints within documents to help players discover weapons, keys, rooms, and gameplay objectives.
- Created and configured Paul's phone conversation UI, including incoming call notifications, contact icon, dialogue panel, and continuation prompts.
- Integrated four phone conversations with the game's narrative, monster defeat events, and gameplay progression.
- Created and configured a dynamic quest objective UI with 23 progressive gameplay objectives.
- Configured objective triggers throughout the hospital and connected objective progression to key pickups, document interactions, and monster defeat events.
- Created a shotgun pickup ambush that replaces an apparently dead body with an active monster.
- Added particle sparkle effects to collectible documents, weapons, and keys to improve visibility.
- Added glowing effects to collectible keys.
- Adjusted key placements and interaction collider sizes to improve item accessibility.
- Implemented post-playtesting improvements to navigation, objective clarity, item visibility, enemy behavior, and player interactions.
- Repaired scene configurations, collider issues, and gameplay interaction conflicts.
- Implemented a hanging body jump scare to enhance the hospital's horror atmosphere.
- Added an interactive environmental scare involving a television that activates after the revolver is collected.
- Added E Interact prompts to health herbs and ammunition throughout the hospital to improve item visibility and interaction clarity.
- Added invisible boundary colliders to prevent players from becoming trapped behind doors.
- Adjusted hanging body physics to create a more convincing falling effect.
- Improved environmental immersion and gameplay accessibility through final level polishing.

**Animations and Animator Controllers**

- Created automatic single and double-door opening, closing, and idle animations.
- Configured Animator state transitions for door opening and closing behavior.
- Created and modified door Animator controllers, including DoubleDoorTest.controller and Door.controller.
- DoubleDoor_Open.anim – Created the double-door opening animation.
- DoubleDoor_Close.anim – Created the double-door closing animation.
- DoubleDoor_IdleClosed.anim – Created the closed-door idle animation to maintain the correct initial door position.
- CafeMonsterController.controller – Configured and modified the Cafe Monster Animator Controller to support idle, walking, table pickup, throwing, melee attacks, and death behaviors.
- CafeMonsterIdle.anim – Configured the Cafe Monster idle animation.
- CafeMonsterPickup.anim – Configured the Cafe Monster table pickup animation.
- CafeMonsterWalk.anim – Configured and modified the Cafe Monster walking animation, resolving positioning and patrol movement issues.
- CafeMonsterDeath.anim – Created and integrated the Cafe Monster death animation.
- CafePuzzleBox_Open – Configured the puzzle chest opening animation to play after successful puzzle completion.
- Configured animation events to synchronize Cafe Monster table pickup, table throwing, melee damage, and attack completion with AI behavior.
- Configured animation transitions, parameters, and looping settings for door and monster animations.
- Resolved door animation glitches, incorrect rotation pivots, animation looping issues, and Cafe Monster movement problems.
- Integrated animated environmental fire effects into the kitchen.
- Created a procedural television static animation using dynamically generated textures.
- Implemented a physics-based falling body sequence triggered by player proximity.

**Audio**

- Sourced and integrated chain rattling sound effects for locked-door interactions.
- Sourced and integrated door creaking sound effects for automatic doors.
- PhoneBuzz.mp3 – Sourced and integrated phone buzzing audio for Paul's incoming calls.
- CafeMonsterIngeneral.mp3 – Sourced and integrated general Cafe Monster sounds with randomized playback intervals and pitch variation.
- CafeMonsterHurt.mp3 – Sourced and integrated damage audio using the existing enemy hit feedback system.
- CafeMonsterDeath.mp3 – Sourced and integrated dedicated Cafe Monster death audio.
- HospitalDoorLocked.mp3 – Sourced and integrated a locked-door sound effect for unsuccessful hospital exit interactions.
- Integrated and configured kitchen fire sound effects.
- Configured spatial audio, volume, pitch, and distance-based audio attenuation for monster and environmental sounds.
- Configured Audio Sources and gameplay events to synchronize sound effects with player interactions and monster behaviors.
- Troubleshot and resolved environmental and monster audio issues caused by multiple active Audio Listeners on minimap cameras.
- HangingBodyDrop.mp3 – Added spatial audio for the falling body jump scare.
- TVStatic.mp3 – Added looping spatial television static audio triggered by revolver collection.
- Configured audio sources, playback triggers, and distance-based attenuation for environmental sound effects.

**Prefabs and Shared Assets**

- DoubleDoorTest.prefab – Reusable automatic double-door prefab.
- DoubleMetalDoors.prefab – Double-door prefab used during door implementation.
- SingleDoor_Automatic.prefab – Reusable automatic single-door prefab.
- CafeKeyInteractionCanvas.prefab – Reusable world-space interaction prompt UI.
- CandleStick prefab – Reusable candle asset with flickering light effects for environmental decoration.
- ItemSparkle.prefab – Reusable particle effect for highlighting collectible documents, keys, and weapons.
- Sparkle_Mat.mat – Created and configured the material used for collectible item sparkle effects.
- Sparkle_Texture.png – Texture used for collectible item sparkle effects.
- CafeteriaBossKey.prefab – Modified the interaction collider radius to improve accessibility after defeating the Cafe Monster.
- CafeMonsterRig.fbx – Customized and integrated the Cafe Monster model and rig using Blender and Unity.
- Sign_DrLayze.png – Created a room signage texture for Dr. Layze's private office.
- Sign_DrLayze_Mat.mat – Created and configured the material for Dr. Layze's office sign.
- Sign_Brass.mat – Configured the brass material used for physical room signage.
- Imported and configured the Special Elite font for horror-themed UI and narrative elements.
- Created and configured puzzle chest models, materials, shaders, textures, render textures, and UI assets.
- Created and configured reusable particle systems and lighting effects.
- Imported and configured kitchen horror props, dead pigs, hanging bodies, and animated fire assets.
- Configured shared UI assets for phone conversations, quest objectives, room names, interaction prompts, and notifications.
- Modified door placements, environmental objects, collectible items, materials, colliders, and gameplay configurations in LockerRoom.unity and the Asylum environment.
- ItemPickupCanvas.prefab – Created a reusable world-space E Interact canvas for health herbs and ammunition.
- TVStatic_Mat.mat – Created a television screen material supporting procedurally animated static.
- TVStaticScreen – Created and configured a television screen object for the static effect.
- Updated LockerRoom.unity with environmental scares, item interaction prompts, and boundary colliders. 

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
- HospitalDwellerAI.cs –  Developed the Hospital Dweller NPC Enemy AI, encompassing wandering, player detection, chasing, attacking, and searching for the player. Implemented radius for the dweller to constrict movement. 
- StartGame.cs - Initialized the start menu for the Game and transitions between scenes. 
- QTEvent.cs - Created a QTE tutorial for the user to understand player movement, control for the camera, how to pick up weapons,aim,reload,and shoot. 
- PauseMenu.cs - Implemented the pause menu for the game to include keyboard shortcuts and pause/resume gameplay. 

**Level design**
- Created StartMenu.unity, which is the start game scene.
- Designed and placed documents in the hospital office.
- Developed an interactive tutorial scene, added weapon placement, NPC for demonstration, prompts, and a button to transition into the hospital.
- Placed hospital dwellesr and developed the animations as well as movements for it that occur within a strict radius
- Configured animations for enemies that includes running,walking, attacking, and death animations.
- Implemented damage from enemies to the player and vice versa.

**Prefabs and Shared Assets**
- HospitalNPC.prefab: added the dweller monster
- Implemented both male and female NPCs.
- HospitalDweller Animator Controller: Added animation states and transitions for NPC behavior.
- Created the artwork for the start screen and integrated it into the rest of the game.
- Designed the tutorial and pause menu UI.

**Testing and Bug Fixes**
- Tested and fixed enemy detection, chase time, and attack behavior.
- Debugged enemy to player damage, transitions between animations, and player navigation.
- Resolved UI visibility issues and inventory related issues.
- Tested transitions between scenes.  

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
- NPC: https://assetstore.unity.com/packages/3d/characters/humanoids/humans/npc-casual-set-00-326131
- CafeMonster: шкатулки - A 3D model collection by Rikki_Bro - Sketchfab 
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
- Chain Sound Asset: https://pixabay.com/sound-effects/search/chain/
- Door Creaking Asset: https://pixabay.com/sound-effects/search/creaking%20door/
- Tv Static: https://pixabay.com/sound-effects/technology-cheap-tv-staticmp3-14523/
- Body drop: https://pixabay.com/sound-effects/film-special-effects-body-hit-ground-250958/
- Cafe Monster Ingeneral noise: https://pixabay.com/sound-effects/nature-pig-grunt-scream-sow-farm-animal-barnyard-creature-vocalizations-429777/
- Cafe Monster Death: https://pixabay.com/sound-effects/film-special-effects-pig-squeal-horror-229155/
- Cafe Monster Hurt: https://pixabay.com/sound-effects/horror-monster-shriek-100292/
- Phone vibration: https://pixabay.com/sound-effects/technology-mobile-phone-vibration-77849/
- Body Sinking noise: https://pixabay.com/sound-effects/people-stomach-gurgle-1-75206/
- HospitalDoor sound: https://pixabay.com/sound-effects/household-trying-to-open-a-locked-door-104302/
  
**Decoration**

- Fire: Free Fire VFX - URP | Fire & Explosions | Unity Asset Store 
