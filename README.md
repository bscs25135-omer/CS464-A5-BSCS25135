# CS464 Assignment 05 · Omer Abdullah · BSCS25135
**Video (90–180 s):** https://drive.google.com/file/d/1JtoHlFzC8DZQEDyVeECBpc5EqMIWrVbL/view?usp=sharing
<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | Flat, neutral lighting keeps menu buttons, titles, and contrast readable without shadows or fog distraction. |
| 1 | crisp | #FFF7E6 · 1.10 | #3E5266 | #C8DCEB · 0.000 | 1 · 8 m | baked | Bright morning sun and a warm courtyard lamp highlight coins while leaving outer pillar corners in cool shadow. |
| 2 | amber | #FFC988 · 0.90 | #3A2D38 | #6E5648 · 0.006 | 2 · 6, 5 m | mixed | Warm afternoon sun and mixed lamps spotlight the green Goal exit and coin lane while keeping the spike corridor dim. |
| 3 | hazy | #FF9B6A · 0.58 | #2B2538 | #4A3844 · 0.014 | 2 · 7, 6 m | baked | Dusk sun and exponential fog soften far walls while baked furnace lamps guide the player through the crusher lane. |
| 4 | moody | #7EA6E0 · 0.28 | #162033 | #1A2639 · 0.022 | 2 · 9, 7 m | realtime | Dim moonlight and dense night fog hide the outer spawn corners so hazards emerge into the lit central arena. |
| 5 | dramatic | #FFD0A8 · 0.48 | #231C2B | #362638 · 0.028 | 3 · 8, 6, 6 m | mixed / baked / realtime | Low dawn sun, thick fog, a mixed Goal beacon, baked key-alcove light, and a Perlin-flickering torch frame the finale. |
## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s · 92° | Animating the child Hinge around its edge pivot swings the panel naturally while keeping the root collider and script transform stable. |
| The curve | an ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s | ClampedAuto tangents ease acceleration and add a subtle mechanical bounce past 92° instead of a robotic linear stop. |
| Close delay · range | 1.5 s · 3 m | Gives the player enough time to roll through or toggle with E within 3 m without the door slamming immediately behind them. |
| Blend · exit time | 0.08 s · at a clip's end only | Short 0.08 s blends keep E-key reversals responsive, while Exit Time on clip-end transitions lets animations finish before resting. |
| Animation Events | Door_Open 0.02 s door-open · Door_Close 0.58 s door-shut | Triggering audio from clip events guarantees sound stays synced with visual motion regardless of which script called SetOpen. |
## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians) | pooled, 12 prewarmed | Procedural rotation and staggered sine bobbing avoid Animator overhead per coin, while PickupPool and FxPool eliminate Instantiate/Destroy spikes. |
## The frame, in a development build

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 21.4 ms | 20.80 ms (render) / 24.51 ms (CPU) | Target 60 fps (16.7 ms); script time dropped from 0.60 ms to 0.25 ms while GPU/render wait (~20.8 ms) dominates the frame. |
| Worst frame | 23.72 ms | 24.51 ms | Unpooled Instantiate(20+) + Destroy + Canvas rebuild in Before; After frame is GPU-bound (20.80 ms Rendering) with 0.25 ms scripts. |
| Batches | 252 | 266 | Static batching on ContributeGI + BatchingStatic props with shared Grey/Floor materials keeps SetPass calls at 16. |
| GC Allocated In Frame | 56.9 KB | 1.3 KB | PickupPool, FxPool, and StringBuilder-based FrameStats cut GC from 56.9 KB (24.5 KB scripts + 32.4 KB UI) to 1.3 KB. |
## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My Directional Light uses Realtime mode with Soft Shadows across all levels so the rolling player ball always casts crisp dynamic shadows, costing one shadow pass per frame. In Level 1, the courtyard Point lamp uses Baked mode, which costs zero runtime draw or shadow overhead but cannot dynamically light moving objects without Light Probes.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The single `Open` boolean parameter (`Animator.StringToHash("Open")`) drives transitions between `Closed`, `Opening`, `Open`, and `Closing` via `DoorController.SetOpen`. Keeping the swing in `Door_Open` and `Door_Close` clips lets artists tune overshoot tangents and Animation Events visually in the Animation window without cluttering gameplay scripts with coroutine timers or manual rotation state.
3. **What allocated in my Update, and what the fix was:** Auditing `Assets/scripts/` showed `Update` loops were mostly clean, while `GameManager`, `Coin`, `Pickup`, and `PowerUp` allocated heavily on collection and bonus waves via `Instantiate` and `Destroy`. I replaced those with `PickupPool` (prewarmed `Stack<PickupSpin>`) and `FxPool`, removed `Coin.Update`, cached `StringToHash`, and made `FrameStats` update 4×/s using a reused `StringBuilder`.
4. **My worst frame before the fix: what it was, what caused it, what it became:** Before the fix (`A5_BEFORE` build), the captured frame was 23.72 ms with 56.9 KB GC allocated (24.5 KB in `Update.ScriptRunBehaviourUpdate`, 32.4 KB in `PostLateUpdate.PlayerUpdateCanvases`) from spawning 20 blue coins and updating UI. After `PickupPool`, `FxPool`, and `FrameStats`, GC dropped to 1.3 KB and script time to 0.25 ms (24.51 ms total, GPU-bound).
5. **What I cut, and why (Part D):** I deliberately left out camera shake on door slams and hazard hits. Because the game uses a fixed top-down camera over narrow platforms and spike corridors, shaking the screen would disorient steering and hurt readability during tight jumps, whereas keeping the camera steady preserves responsive control and keeps the two-second intro focused on lighting.
## Credits

- pickup.wav, hit.wav, click.wav, win.wav, lose.wav, music_loop.wav, hum_loop.wav, door-open.wav, door-shut.wav · BSCS25135 · Assets/Audio/CREDITS_SOURCES.txt · CC0 / Public Domain
