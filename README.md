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


