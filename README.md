# Forest Spirit

> A calm platform game about collecting lights in an ancient forest.

Name: Nazlican Kanoglu · Student No: [ ] · GitHub: nazlkngl
Unity version: 6000.6.9f1
Figma board: [link]

## 1. Concept
A 2D platform game set in a glowing forest. The player controls a small spirit, jumps between platforms and collects lights before time runs out. This milestone is a UI prototype; gameplay is simulated with test keys.

## 2. Core Mechanic
- The player: moves left/right, jumps and collects lights
- Win when: 20 lights collected
- Lose when: time (90 s) runs out or lives reach 0

## 3. Controls
| Key / Input | Action |
|---|---|
| A / D | Move (planned) |
| Space | Jump (planned) |
| ESC | Pause / Back |
| Arrows, W / S + Enter | Navigate and select |
| C / H | Test: collect / take damage |

## 4. UI Vision
- Feel: calm, magical and clean.
- Inspiration: Ori and the Blind Forest (text-only menu, soft blue glow on the selected item, side tabs in options).
- At a glance: the glow shows the selection; score, time and lives stay at the top.

## 5. Style Guide
- Font: Alegreya Sans
- Colours: #DBEDFF (text), #4D99FF (glow), #03050D (panels)
- Button style: text only with a soft glow when selected
- Reference resolution: 1920 × 1080, Match 0.5

## 6. Project Structure
Assets/ Scenes, Scripts, Art/UI, Fonts, Prefabs, Audio
Scenes in build order: 0 Splash · 1 MainMenu · 2 Game

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Title, loading bar | Main Menu (auto) | Planned |
| 2 | Main Menu | Title, Start, Options, Exit | Game, Settings | Planned |
| 3 | Settings | Volume, music, quality, controls tab, Back | Main Menu / Pause | Planned |
| 4 | Game HUD | Score, time, lives, Pause | Pause, Game Over | Planned |
| 5 | Pause | Resume, Options, Main Menu | Game, Settings, Main Menu | Planned |
| 6 | Game Over / Win | Result, score, Restart, Main Menu | Game, Main Menu | Planned |

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Buttons | Punch scale | Click | DOPunchScale | Planned |
| 2 | Title | Breathing | Loop | DOScale + Yoyo | Planned |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Planned |
| 4 | Score text | Pop | Score changes | DOPunchScale | Planned |
| 5 | Game Over panel | Scale in + fade | Game ends | DOScale, DOFade | Planned |

## 9. Playtest
(Filled in class on 17 December.)
- Tester:
- What confused them:
- What they liked:
- What I changed after the test:

## 10. AI Use
Claude (Anthropic): UI scripts, the editor script that builds the screens, and the README draft.

## 11. Credits & Licences
- Alegreya Sans, SIL Open Font License: https://github.com/google/fonts/tree/main/ofl/alegreyasans
- Background image: [source link and licence]
- DOTween (Demigiant): http://dotween.demigiant.com
