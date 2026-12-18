# StarGlam-OS

A Y2K (2006) Nickelodeon-inspired (*iCarly*, *Victorious*) social simulation and mystery game blending a **2D pink bedroom desktop OS (`StarGlam Buddy`)** with a **3D school hallway**.

## Submission Note
Due to file size and Google Drive storage limitations, the playable build and the fine-tuned local LLM model file (`gemma-3-4b-it.Q4_K_M.gguf`) are not included in this repository. All core C# scripts developed so far are uploaded here so the game's architecture, logic, and composition can be reviewed.

## Tech Stack
* **Engine:** Unity 6
* **AI / Local LLM:** Fine-tuned `Gemma 3 4B` (`Q4_K_M.gguf`) running locally inside Unity with GPU acceleration
* **Spaces:** 2D Desktop Messenger UI (`StarGlam Buddy`) + 3D School Hallway

## Characters (5-Character Scope)
* **Sera (`@Sera_V`)**: Playable protagonist navigating both the 2D desktop OS and the 3D school hallway to investigate clues behind the leaked party photo.
* **Mia (`@Mia_xo`)**: Sera's close friend and a central chat partner tied to the party photo and the strange detail in the mirror.
* **Leo (`@Leo_99`)**: A playful, energetic hallway NPC linked to the camcorder clue.
* **Evan**: A laid-back skater NPC who keeps a casual attitude even when things feel slightly off.
* **Maya**: The fifth member of the group who rounds out the social dynamics and overarching mystery (part of the planned story expansion).

## Key Technical Work & Troubleshooting
* **UI & Input Overlap Fix:** Resolved an issue where typing inside the `StarGlam Buddy` chat (`E`, `WASD`) leaked into hallway interactions and avatar movement. Updated `HallwayDialogueUI`, `NPCDialogueTrigger`, and `PlayerMovement` to block input/movement while `StarGlamOS_Canvas` is active or focused.
* **Local LLM Integration:** Connected on-device chat responses with Y2K slang tone and clue-reactive prompts while evaluating edge cases and response consistency.
