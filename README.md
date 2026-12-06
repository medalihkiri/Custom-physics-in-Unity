# Unity Custom Physics & Real-Time Fracture Engine

Custom C# rigidbody physics solver and real-time mesh fracture engine for Unity—implemented from scratch without Unity's `Rigidbody` solver—alongside a sub-stepped triangle-mesh collision prototype.

## How to Use

### Option A — Fracture Engine (`FractureEngine/`)
1. Copy `FractureEngine/` into your Unity `Assets/` folder (requires `TextMeshPro` for `PerformanceDebugger`).
2. Add `PhysicsSimulationManager` to a scene object and configure `timeStep` (`0.02`) and `subSteps` (`10`).
3. Attach `CustomPhysicsBody` to dynamic objects (`mass`, `restitution`, `staticFriction`, `dynamicFriction`, `fractureThreshold`) and register them with `PhysicsSimulationManager`.
4. Attach `FractureManager` / `FragmentManager` to destructible objects to trigger energy-threshold shattering on high-velocity impacts.

### Option B — Triangle-Mesh Collision Prototype (`MeshCollisionPrototype/`)
1. Open `MeshCollisionPrototype/shards.unity` in Unity (or attach `PhysicsSimulationManager.cs` + `CustomPhysicsBody.cs` from `MeshCollisionPrototype/`).
2. Assign target `MeshRenderer` obstacles to `PhysicsSimulationManager.meshRenderers` for exact `ClosestPointOnTriangle` collision resolution.

## Structure

- `FractureEngine/` — `CustomPhysicsBody.cs`, `PhysicsSimulationManager.cs`, `FragmentManager.cs`, `PerformanceDebugger.cs`, `Fracture3/` (`FractureManager.cs`, `CustomRigidbody.cs`, `RigidbodyFragment.cs`, `CustomCollision.cs`, `GroundCollision.cs`)
- `MeshCollisionPrototype/` — Sub-stepped mesh collision solver + `shards.unity` scene
- `docs/OverviewPhysique.docx` — Technical architecture report
