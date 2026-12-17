# LabSafe V3 - decision-based training upgrade

This is a separate working copy of the verified LabSafe V2 source. The V3 scene is included, generated in Unity 6.7 LTS. Structural QA passed for 4/4 checkpoints, trainee camera and imported cart. The briefing and start of training were observed in Editor Play mode. Windows standalone build succeeded and was manually smoke-tested by Lakshit. Full branch-by-branch QA and physical headset validation are outside the current scope.

## Generate and test V3

1. Add this unzipped folder in Unity Hub using the installed Unity 6.7 LTS editor.
2. Wait for script import. Open Assets/LabSafe/Scenes/LabSafe.unity.
3. Select LabSafe > Generate V3 and Run QA. This recreates the laboratory, imports the original utility cart, adds detailed room elements and produces optimized mesh batches.
4. Check the Console for structural QA PASS. Press Play.
5. Start the training briefing with Enter. Move with WASD and the mouse. Inspect each station with E; answer with 1 or 2. Esc cancels the question. R restarts after the results screen.
6. Verify the final score, timer, repeat training, correct/incorrect paths, movement, and the imported cart.
7. Select LabSafe > Build Windows Desktop after stopping Play. Verify Builds/Windows/LabSafe.exe and launch it. Windows build was produced successfully and smoke-tested.

## V3 design and changes

- Training briefing and contextual decision prompts.
- Four safety decisions, balanced choice positions, feedback on each response.
- Results screen summarizing completion, accuracy, and fixed elapsed time.
- More detailed washable wall panels, floor joints, laboratory equipment, sample tubes, signage and exit marking.
- Original imported cart OBJ, materials, colliders, real-time lighting and modular layout.
- Reproducible scene generator and 29 generated optimized mesh assets (V2 baseline: 21).
- Structural scene validation command and Windows build menu.

## Verified V2 results

- All four original review stations completed before and after mesh batching.
- Editor screenshots: before, 526-714 draw calls and 106.3-134.7 FPS; after, 352-527 draw calls and 111.1-125.7 FPS. Different viewpoints; not a matched-camera benchmark.
- V3 compiled in Unity and generated successfully. V3 structural checks passed; editor briefing/start and user-reported standalone play were verified. Physical headset testing was not performed.

This is a desktop training demonstration, not validated lab instruction, a professional XR deployment, or a headset-tested VR application.


