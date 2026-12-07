# Hollowlight

**A 3D Psychological Adventure and Exploration Game**

## Game Description

Hollowlight is a 3D psychological adventure game inspired by Plato's *Allegory of the Cave*.

The story follows a mysterious man who awakens inside a pitch-black cave with no memory of how he arrived there. Lost and surrounded by darkness, he encounters a small, comforting flame that offers to guide him through the unknown.

The flame becomes his only source of light and direction. However, as the journey progresses, an important question emerges:

**Can the light guiding you always be trusted?**

Hollowlight explores themes of trust, perception, reality, and the consequences of blindly following guidance.

## Core Mechanic — Guiding Flame

The current proof of concept focuses on the **Guiding Flame and Light Reveal** mechanic.

Players can:

- Explore a dark 3D environment using third-person movement.
- Use a floating flame as their primary source of illumination.
- Press **G** to send the flame toward a hidden objective.
- Watch the objective become illuminated when the flame reaches it.
- Recall the flame to the player.
- Follow the revealed path and reach the objective to complete the prototype.

This mechanic demonstrates the player's dependence on the flame to discover what is hidden in the darkness.

## Controls

| Key | Action |
|---|---|
| W, A, S, D | Move |
| Mouse | Look around |
| G | Guide or recall the flame |
| Esc | Unlock mouse cursor |

## Planned Features

Future development goals include:

- **Sanity and Perception System:** A meter that changes how the player experiences and interprets reality.
- **Trust vs. Question Mechanic:** Decisions where players choose whether to follow the flame or question its guidance.
- **Environmental Puzzles:** Exploration challenges that require observation and interaction.
- **Guiding Flame Abilities:** Unique abilities connected to the flame and its illumination.
- **Psychological Narrative:** A deeper story exploring truth, illusion, trust, and free will.
- **Cave Exploration:** A larger navigable environment containing hidden paths, discoveries, and challenges.

## Development Information

- **Engine:** Unity 6
- **Language:** C#
- **Platform:** PC / Web Browser (Unity Web)
- **Development:** Solo
- **Current Stage:** Core Mechanic Proof of Concept
- **Target Audience:** Ages 13+
- **Final Project Deadline:** December 6, 2026

## Project Goal

The goal of this prototype is to demonstrate Hollowlight's central gameplay concept: using a mysterious guiding flame to reveal hidden objectives in an otherwise dark environment.

The prototype serves as the foundation for expanding Hollowlight into a larger psychological adventure game.

The final project aims to deliver a short, playable experience that demonstrates the game's central themes through interactive mechanics.

## Development Risks and Mitigation

Because Hollowlight is being developed by a solo developer, careful planning and scope management are important.

The following risks have been identified:

| Risk | Potential Impact | Mitigation Strategy |
|---|---|---|
| WebGL performance problems | Lighting and visual effects may reduce browser performance. | Use lightweight lighting, limit expensive effects, and test browser builds regularly. |
| Sanity system complexity | Environmental changes and perception effects may take longer than expected. | Begin with a basic meter and one visual effect before expanding the system. |
| Trust vs. Question mechanic | Connecting player decisions to gameplay systems may be challenging. | Implement one meaningful choice with clear feedback before adding additional decisions. |
| Limited development time | Solo development may make it difficult to complete every planned feature. | Prioritize essential gameplay mechanics and a short, complete experience. |
| Cave environment development | Building a large 3D cave could require significant time and optimization. | Create a small, reusable cave environment using modular geometry. |
| Last-minute build failures | Unity Web builds or itch.io uploads may encounter unexpected errors. | Test browser builds throughout development and publish before the final deadline. |

### Risk Management Strategy

The development approach prioritizes functionality before complexity.

Each mechanic will first be implemented in a simple, testable form. Additional visual effects, environmental details, and gameplay complexity will be added only after the core systems function reliably.

If development falls behind schedule, optional features will be reduced to protect the completion of the main gameplay experience.

## Development Milestones

The following milestones establish a realistic development schedule leading to the final project deadline.

| Target Date | Milestone | Deliverables |
|---|---|---|
| October 28, 2026 | Proof of Concept Complete | Third-person movement, guiding flame, objective reveal, completion trigger, Web build, and itch.io publication |
| November 10, 2026 | Core Gameplay Systems | Trust vs. Question mechanic and sanity/perception system |
| November 17, 2026 | Playable Cave Environment | Navigable cave environment and expanded guiding flame abilities |
| November 24, 2026 | Gameplay Integration and UI | Short playable sequence, integrated mechanics, and player instructions |
| December 1, 2026 | Testing and Optimization | Bug fixes, browser performance testing, and gameplay improvements |
| December 6, 2026 | Final Release and Documentation | Final playable build, updated README, completed project documentation, and submission |

These milestones are planning targets and may be adjusted based on development progress.

## Project Management

Hollowlight uses **GitHub Projects** to organize and track development.

**Project Board:** [HollowLight - Development Roadmap](https://github.com/users/jarayiusstewart-hash/projects/1)

The board contains three development stages:

- **Todo:** Planned features and tasks that have not yet been started.
- **In Progress:** Features currently being implemented or tested.
- **Done:** Completed and tested tasks.

Development work is tracked through GitHub Issues connected to the project board.

Issues include descriptions, development goals, and milestone assignments.

### Completed Proof-of-Concept Tasks

- Third-person player movement and camera controls.
- Guiding flame movement and illumination.
- Hidden objective reveal mechanic.
- Objective completion trigger.
- Unity browser build and testing.
- Prototype publication on itch.io.

### Planned Development Tasks

- Implement Trust vs. Question choice mechanic.
- Implement sanity and perception system.
- Create a playable 3D cave environment.
- Expand flame guidance and player abilities.
- Implement a short gameplay sequence.
- Add player interface and instructions.
- Complete final testing and browser optimization.
- Prepare final release and documentation.

## Team Roles and Ownership

**Team Structure:** Solo Developer

As the sole developer, I am responsible for:

- Gameplay programming and mechanics.
- Player movement and camera systems.
- Guiding flame behavior and abilities.
- Level and environment design.
- User interface development.
- Testing, debugging, and optimization.
- GitHub project management.
- Web build creation and itch.io publishing.

All GitHub development issues are assigned to the solo developer.

If additional team members join later, responsibilities and issue ownership will be updated accordingly.

## Scope and Development Priorities

To keep the project achievable by December 6, development is divided into essential and optional features.

### Must — Beta Features
- Functional third-person movement and camera.
- Guiding flame navigation and illumination.
- Navigable cave environment.
- Hidden objective reveal and completion.
- Short playable sequence with a clear ending.
- Playable WebGL browser build.

### Deferred Features — Outside Locked Beta Scope
- Sanity and Perception System.
- Trust vs. Question decision mechanic.
- Additional guiding flame abilities.
- Expanded environmental puzzles and cave areas.
- Additional story content and branching decisions.

These features remain part of the long-term vision for Hollowlight but are not required for the locked Beta build. Development through the Release Candidate will focus on fixes, balancing, optimization, and polish.
## Testing and Quality Assurance

Hollowlight will be tested throughout development in both the Unity Editor and a desktop web browser.

Testing will focus on:

- Reliable player movement and camera controls.
- Correct guiding flame behavior.
- Proper objective reveal and completion.
- Functional player decisions and perception changes.
- Acceptable browser performance.
- Clear gameplay instructions.
- Successful completion of the playable experience.

Browser builds will be tested regularly to identify compatibility or performance problems before the final release.

## Project Links

- **GitHub Repository:** [Final-Project-Game](https://github.com/jarayiusstewart-hash/Final-Project-Game)
- **GitHub Project Board:** [HollowLight - Development Roadmap](https://github.com/users/jarayiusstewart-hash/projects/1)
- **Playable Prototype:** Published on itch.io (https://jarayiusstewart-hash.itch.io/hollowlight).

## Final Vision

Hollowlight is intended to challenge the player's relationship with guidance, truth, and perception.

Rather than simply following a source of light through darkness, players will gradually confront the possibility that the very thing helping them may also be controlling what they are allowed to see.

**The central question remains: Can the light guiding you always be trusted?**

## Proof of Concept Demonstration

Watch the Hollowlight guiding flame navigation
Proof of Concept:

[Hollowlight - Proof of Concept Demo](https://youtu.be/pLFkpPXTDoM)

Unity Editor testing: Passed (3/3 trials).
WebGL verification: Pending.

## Vertical Slice — Alpha Build (November 11, 2026)

### Play the Game

**Live WebGL build:** https://jarayiusstewart-hash.itch.io/hollowlight

**Playtesting plan:** [TestPlan.md](TestPlan.md)

### Release Notes

**Included in this build:**
- Third-person player movement and camera controls.
- A dark cave with branching corridors.
- A guiding flame that follows a series of waypoints through the cave.
- On-screen instructions for movement and flame controls.
- A hidden objective that players can discover.
- An objective completion message and the ability to restart using R.
- A playable WebGL build hosted on itch.io.

**Not yet implemented:**
- Sanity and perception system.
- Trust-versus-question decision mechanic.
- Additional player abilities.
- Expanded cave environments and gameplay content.

**Known bugs and limitations:**
- After reaching the objective, recalling and sending the flame out again can cause it to retrace its previous route.
- The current build contains one short gameplay sequence and placeholder visuals.

### How to Build and Deploy Hollowlight

1. Clone or download this GitHub repository.
2. Open the project in Unity 6 with the required project packages installed.
3. Open `Assets/Scenes/HollowLight_Prototype.unity`.
4. Save the scene and select **File → Build Profiles**.
5. Select **Web** as the active build platform.
6. Confirm `HollowLight_Prototype` is enabled in the Scene List.
7. Click **Build** and choose a new output folder outside the `Assets` folder.
8. Wait until Unity reports that the build succeeded.
9. Open the output folder and confirm it contains `Build`, `TemplateData`, and `index.html`.
10. Select those three items and compress them into a ZIP file, with `index.html` at the root of the ZIP.
11. Open the Hollowlight project editor on itch.io and upload the ZIP.
12. Check **This file will be played in the browser**, and disable browser play for older builds.
13. Save the itch.io page and test the published game in a browser.

### Playtesting

The Vertical Slice will be tested with other students during Testing Session 1. Feedback will be recorded using the questions and measurements in [TestPlan.md](TestPlan.md) and used to prioritize improvements for the Beta milestone.

## Beta Build — November 2026

### Release Notes

**Changes Since Alpha**
- Added rock textures to cave walls, floors, and ceilings to improve visual clarity and movement perception.
- Improved guiding flame navigation using Unity's NavMesh system.
- Adjusted cave lighting to create a darker, more immersive environment.
- Addressed the three main issues identified during Testing Session 1.
- Tested the updated gameplay and published a new WebGL build on itch.io.

**Current Beta Features**
- Third-person movement and camera controls.
- Dark, navigable cave environment.
- Guiding flame navigation and objective discovery.
- Hidden objective reveal and completion system.
- On-screen controls and level restart.
- Playable browser build.

**Deferred Features and Scope Changes**
- Sanity and Perception System — not included in Beta.
- Trust vs. Question Choice Mechanic — not included in Beta.
- Additional Guiding Flame Abilities — postponed.
- Expanded cave environments and additional story content — outside the current Beta scope.

These features remain part of the broader Hollowlight concept but are not committed to the Release Candidate or final release.

**Known Bugs and Limitations**
- The game currently contains one short playable sequence.
- The flame may retrace its previous route when sent toward the objective again.
- Some planned psychological gameplay mechanics are not implemented.

**Beta Content Lock**

The current Beta build is content-locked. Further work before the final release will focus on bug fixes, gameplay balancing, performance improvements, and polish rather than introducing major new mechanics.

**Playtesting Documentation**

See [FEEDBACK.md](FEEDBACK.md) for the Testing Session 1 findings and completed improvements.

**Play the Beta Build**

https://jarayiusstewart-hash.itch.io/hollowlight

## Project Postmortem

The postmortem reflects on the development of Hollowlight as a solo developer. It covers the game's inspiration, successes, challenges, scope and time management, playtesting feedback, personal growth, lessons learned, and future development plans.

**View Postmortem:** [Hollowlight — A Solo Developer's Postmortem](https://docs.google.com/document/d/1YXyvaF9X8tl04GZHyFIbRJCLUmC5RcnZ/edit?usp=sharing&ouid=118217475948280326326&rtpof=true&sd=true)

## Final Presentation

The final presentation covers the concept and inspiration behind Hollowlight, its core gameplay mechanics, development challenges, solutions, and future development plans.

**View Presentation:** [Hollowlight — Final Presentation](https://docs.google.com/presentation/d/1Io6slHLYTGfX8Fzol39k7dlsEIcOO_eU/edit?usp=sharing&ouid=118217475948280326326&rtpof=true&sd=true)
