# THE HEIST

## Summary
A Unity first-person sci-fi game where players steal data orbs while avoiding security drones in an escalating difficulty system.

## Key Features
- First-person Rigidbody movement system
- AI drone pursuit with dynamic speed scaling
- Progressive difficulty via security alert levels
- Orb collection + terminal-based progression system
- Win/lose state with respawn mechanics

## Tech Stack
- Unity / C#

## My Role / What I Built
- Designed and implemented core gameplay systems including player movement, AI behavior, and progression logic
- Built drone AI pursuit and difficulty scaling system
- Implemented physics-based interaction systems and game state management



---

## Full Details

**The Heist** is a first-person sci-fi action and collection game built in **Unity using C#**. Set inside a futuristic neon city, players infiltrate a secured area and collect energy orbs in order to unlock a high-security vault portal while avoiding increasingly aggressive security drones.

As objectives are completed, the city enters higher alert states that increase difficulty through environmental changes and additional enemy pressure.

Originally developed as a school final project, this game was expanded into a portfolio project to demonstrate programming, game system design, and Unity development skills.


## Gameplay

### Objective

Players must:

* Explore the city
* Locate energy orbs
* Carry one orb at a time
* Return orbs to matching terminals
* Survive escalating security levels
* Unlock the final terminal
* Escape through the portal

---

## Features

### Core Systems

* First-person movement system
* Physics-based movement using Rigidbody
* Jumping system with double-jump prevention
* Lives and respawn system
* Win/Lose states

### Gameplay Mechanics

* Orb collection and delivery system
* Terminal interaction system
* Progressive security alert system
* Portal unlock progression
* Health pickups

### AI Systems

* Drone pursuit behavior
* Dynamic drone activation
* Increasing drone speed based on progression

### Visual Features

* Particle systems
* Dynamic environmental lighting
* Rotating collectibles
* UI notifications and instructions

---

## Story

You infiltrate a futuristic city vault system in order to steal valuable energy resources.

The vault remains locked until enough energy signatures are collected and transferred into security terminals throughout the city.

Each successful transfer increases the city's alert level.

As security escalates:

* More drones activate
* Drone movement speed increases
* Environmental conditions change
* Escaping becomes increasingly difficult

Once all objectives are complete, the final terminal unlocks the escape portal.

---

## Controls

| Action        | Input |
| ------------- | ----- |
| Move Forward  | W     |
| Move Left     | A     |
| Move Backward | S     |
| Move Right    | D     |
| Jump          | Space |
| Look Around   | Mouse |

---

## Technologies Used

### Engine

* Unity

### Language

* C#

### Unity Systems

* Rigidbody Physics
* Colliders
* Trigger Systems
* Particle Systems
* Transform Manipulation
* UI System
* Object Instantiation
* Object Destruction
* Scene Management

---

## Technical Concepts Demonstrated

### Programming

* Classes
* Methods
* Properties
* Variables
* References
* Arrays
* Conditional Logic
* Object-Oriented Programming

### Game Development Concepts

* AI behavior
* Player movement systems
* Collision and trigger interactions
* Progression systems
* Difficulty balancing
* Event-driven gameplay

---

## Major Scripts

### GameManager.cs

Handles:

* Overall game progression
* Alert level management
* Portal activation
* Lives system
* Drone activation
* Respawning
* Orb tracking

### Movement.cs

Handles:

* Player movement
* Jumping
* Collision detection
* Pickup interactions

### Drone.cs

Handles:

* AI movement
* Player pursuit
* Speed adjustments
* Activation behavior

### Look.cs / Camera.cs

Handles:

* Horizontal camera movement
* Vertical camera movement
* Rotation limits

### Rotate.cs

Handles:

* Continuous object rotation for collectibles and visual elements

---

## Challenges & Solutions

### Challenge:

Drone pursuit created excessive pressure during later stages.

### Solution:

Implemented health pickups and adjusted progression systems to maintain challenge while improving gameplay balance.

---

### Challenge:

Jumping mechanics initially allowed unintended movement behavior.

### Solution:

Adjusted collision and jump handling to prevent repeated jumping exploits while preserving intended controls.

---

## Future Improvements

Potential future additions:

* Additional levels
* Advanced AI pathfinding
* Additional enemy types
* Save systems
* Expanded story progression
* More interactive environments

---

## How To Run

### Requirements

* Unity Hub
* Compatible Unity Editor version

### Installation

1. Download or clone the repository

2. Open Unity Hub

3. Select:

Add Project

4. Navigate to the project folder

5. Open the project

6. Open the main scene

7. Press Play

---

## Known Limitations

* Drone movement currently uses direct pursuit instead of advanced pathfinding
* Imported environment assets are used for world design
* Gameplay balancing can still be further refined

---

## Credits

Environment assets and third-party content belong to their respective creators.

Game systems, scripting, gameplay design, balancing, and implementation were developed as part of this project.

---

# THE HEIST

*A Unity first-person sci-fi experience focused on exploration, escalating tension, and progression-based gameplay.*
