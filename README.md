# RELAY · Pulse

A single-player rooftop parkour and combat game for Windows by Muhammad Umair Sheikh. Built with Unity 6000.6.2f1.

![District menus and gameplay](Media/Pulse.jpg)

Choose **Kira** for speed, **Vale** for defense or **Rook** for close-range crowd control. Press **C** to switch runners, **Tab** to preview loadouts and **U** for skills. Press **V** to change mode, **A / D** to choose a district and **Enter** to start.

- **Campaign** — Take the rooftops or ride the moving platforms through four districts. Collect both route caches over multiple attempts and beat each district boss.
- **Endless Practice** — String the districts together without a timer and beat your distance record.
- **Gauntlet** — Learn the double jab, low sweep and heavy strike. Survive a two-on-one fight and defeat the boss in wave five. Rematches rotate the opening matchup.

![Combat and boss encounters](Media/Signal-Combat.jpg)

Move with A / D, jump with Space and slide with S. Jump up the three steps or slide under the first one. Jump close to a shutter or striped barricade to grab either edge. Hold toward it to climb or release movement to hang.

Press **J** for punches (jab, cross, uppercut), **K** for kicks (roundhouse, push kick) and **L** just before impact to counter. In the air, J punches and K kicks. Left Shift dashes and X activates your signature power when charged.

Each district has original music, a combat percussion layer and its own ambience. Adjust each mix in Settings. [Audio source and rendering instructions](Tools/Audio).

[Full controls and rewards](Docs/Controls.txt) · [Credits and licenses](ThirdPartyNotices.txt) · [Play checks](Tests/PlayChecks)

## Across the districts

![The four districts during gameplay](Media/Districts.jpg)

Follow the elevated train at sunset in Cinder Line, cross the working harbor in Night Current, dodge the vents below the molten metal chutes in Blast Furnace and climb into the snowy peaks of White Silence. Cyan edges mark landing surfaces across all four districts.

## Run the current source

1. Clone this repository and add its root folder in Unity Hub.
2. Open it in Unity 6000.6.2f1 and let Unity restore the packages.
3. Open Assets/Scenes/CinderLine.unity and press Play. All modes use this scene.
4. For a Windows build, select Windows x86-64 in Build Profiles and build with CinderLine as the only enabled scene. Keep Relay.exe with its data folder and libraries.

## Original submission

The earlier [Windows release](../../releases), [gameplay clip](Media/Relay-Motion.mp4) and design files document the submission build. The screenshots above show the Signal update using preview profiles.
- [Game design document](Docs/RELAY-Game-Design.pdf) · [Editable Word document](Docs/RELAY-Game-Design.docx)
- [Project presentation](Docs/RELAY-Presentation.pdf) · [PowerPoint](Docs/RELAY-Presentation.pptx)
- [Google Play listing concept](Docs/RELAY-Play-Store.png) · [PDF](Docs/RELAY-Play-Store.pdf) · [Icon](Media/RELAY-Icon.png) · [Feature graphic](Media/RELAY-Feature.png)
