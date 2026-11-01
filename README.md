# Twisted Porcus 

## Overview

## Start Scene

## How To Play

## Technology Requirements

## Known Problem Areas

## Manifest

### Ishmael 

### Monia 

### Yash 

### Aditi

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
