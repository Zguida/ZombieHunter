# ZombieHunter

A **Unity** survival/shooter project centered on responsive **hitscan combat**, **entity animation**, **AI pathfinding**, and **dynamic spawning**.

## Core Systems & Focus Areas

- **Hitscan Mechanics:** Instant raycast firing from the player/camera perspective with target hit detection, damage/impact handling, and visual/audio feedback.
- **Entity Animation:** State-driven animations for entities/zombies (such as idle, chase/locomotion, attack, and hit/death states) synchronized with gameplay behavior.
- **Pathfinding:** Autonomous navigation around obstacles and level geometry so entities route toward targets dynamically rather than moving in straight lines.
- **Dynamic Spawning:** Runtime wave or point-based spawning logic that instantiates or pools entities across spawn locations and adjusts pacing over time.

## Gameplay & Architecture Overview

- **Combat Loop:** Aim, fire hitscan shots, register hits against active entities, and react to incoming threats while managing waves/spawns.
- **AI & Navigation:** Spawned entities initialize their navigation targets, follow pathfinding routes through the environment, and transition through animation states based on distance, state, and damage.
- **Spawning System:** Controls where, when, and how many entities enter play, keeping pressure steady without overwhelming static scene setups.

