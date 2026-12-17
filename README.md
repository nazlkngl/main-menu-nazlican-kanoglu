# Forest Spirit

> A calm platform game about collecting lights in an ancient forest.

Name: Nazlican Kanoglu ·  240404006 · GitHub: nazlkngl
Unity version: 6000.6.9f1
Figma board: https://www.figma.com/design/R2g4Vt8uN9KdR77Yzp3ZSx/Untitled?node-id=0-1&t=i19yews1hkezeePE-1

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
- ALSO BACKGROUND


## 5. Style Guide
- Font: Alegreya Sans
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
| 6 | Splash logo | Scale up + fade in | Scene start | DOScale (OutBack), DOFade | Done |
| 7 | Splash screen | Fade to black, then Main Menu opens | Bar full | DOFade | Done |
| 8 | Settings panel | Pop + fade in (0.3 s), faster close (0.15 s) | Open / Back / ESC | DOScale, DOFade | Done |

## 9. Playtest

- Tester: ecem nur burgu
she said it  feels like ori the blind forest which is the game i ispired. she also added  the bacgkground look a bit complicated so i wil change the bacgkground.

## 10. AI Use
 UI scripts, the editor script that builds the screens and  for the readme structure and animmation scripts.
## 11. Credits & Licences
- Alegreya Sans, SIL Open Font License: https://github.com/google/fonts/tree/main/ofl/alegreyasans
- Background image: https://tr.pinterest.com/pin/992480836639529900/
- DOTween (Demigiant): http://dotween.demigiant.com
