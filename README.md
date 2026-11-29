# Portfolio Task 4: Custom Inspector & NavMesh AI

## Overview
This project implements a finite state machine (FSM) enemy AI using Unity's NavMesh system alongside a custom Unity Editor Inspector (`EnemyAIEditor`) that streamlines waypoint creation and live state debugging.

## Scene & Setup Requirements
- **Unity Version:** Unity 2022.3+ / Unity 6 (with the `AI Navigation` package installed)
- **NavMesh:** Ensure a `NavMeshSurface` is baked on the walkable level geometry.
- **Player Tag:** Ensure the player GameObject is tagged `"Player"` so `EnemyAI` can detect and chase it automatically.

## How to Use the Custom Tool (`EnemyAIEditor`)
1. Select the **Enemy** GameObject (or any GameObject with the `EnemyAI` component attached) in the **Hierarchy**.
2. In the **Inspector**, locate the **Waypoint Automation Tools** section at the top of the `EnemyAI` component:
   - **Add Waypoint at Enemy:** Automatically spawns a uniquely named waypoint GameObject at the enemy's current world position, assigns it to the `waypoints` list, selects it for immediate positioning, and registers full Undo (`Ctrl+Z`) support.
   - **Clear All Waypoints:** Safely deletes all assigned waypoint GameObjects from the scene and clears the `waypoints` list in one click.
3. **Validation & Live Debugging:**
   - A warning banner alerts designers if no waypoints are assigned.
   - Enter **Play Mode** to monitor the enemy's active FSM state (`Patrol` or `Chase`) in real time inside the Inspector.
