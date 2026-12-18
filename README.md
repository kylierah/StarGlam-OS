# StarGlam-OS

A Y2K (2006) Nickelodeon-inspired (*iCarly*, *Victorious*) social simulation and mystery game blending a **2D pink bedroom desktop OS (`StarGlam Buddy`)** with a **3D school hallway**.

## Submission Note
Due to file size and Google Drive storage limitations, the playable build and the fine-tuned local LLM model file (`gemma-3-4b-it.Q4_K_M.gguf`) are not included in this repository. All core C# scripts developed so far are uploaded here so the game's architecture, logic, and composition can be reviewed.

## Tech Stack
* **Engine:** Unity 6
* **AI / Local LLM:** Fine-tuned `Gemma 3 4B` (`Q4_K_M.gguf`) running locally inside Unity with GPU acceleration
* **Spaces:** 2D Desktop Messenger UI (`StarGlam Buddy`) + 3D School Hallway

## Characters (5-Character Scope)
* **Sera (`@Sera_V`)**: Playable protagonist navigating both spaces to uncover clues
* **Mia (`@Mia_xo`)**: Close friend tied to the leaked party photo and mirror clue
* **Leo (`@Leo_99`)**: Playful hallway NPC linked to the camcorder clue
* **Evan**: Laid-back skater NPC in the hallway
* **[5th Character]**: [Brief description]

## Key Technical Work & Troubleshooting
* **UI & Input Overlap Fix:** Resolved an issue where typing inside the `StarGlam Buddy` chat (`E`, `WASD`) leaked into hallway interactions and avatar movement. Updated `HallwayDialogueUI`, `NPCDialogueTrigger`, and `PlayerMovement` to block input/movement while `StarGlamOS_Canvas` is active or focused.
* **Local LLM Integration:** Connected on-device chat responses with Y2K slang tone and clue-reactive prompts while evaluating edge cases and response consistency.

## Artistic Statement
This project grew out of my love for mid-2000s Nickelodeon shows like *iCarly* and *Victorious*. Combining that playful Y2K high school vibe with the modern return to analog nostalgia in the AI era, I built a social simulation game that moves between a private desktop messenger and a 3D school hallway. Aside from the midterm project, this was my first full game development experience—learning 3D logic, colliders, UI behavior, and debugging through trial and error—and I plan to continue refining the systems and expanding the full five-character story.
