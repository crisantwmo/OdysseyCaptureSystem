A technical demonstration in Unity 6 exploring advanced gameplay systems, decoupled camera architectures, and state-driven character possession mechanics.

Technical Highlights
	•	Decoupled Camera System: Implemented a custom CameraOrbit script that operates independently from the player's hierarchy. This prevents "jitter" and allows for smooth, spherical rotation around the target using a spherical coordinate system.
	•	State-Driven Possession (The Host Pattern): Developed a scalable architecture using a base Host class. This allows for seamless transitions between different entities (Frog, Elephant) by managing state-specific inputs and physics.
	•	Advanced Physics Handling:
	◦	Utilized Continuous Collision Detection on high-velocity projectiles (The Hat) to eliminate "tunneling" through environment colliders.
	◦	Implemented a fail-safe return system using coroutines and MoveTowards for robust object retrieval.
	•	Input Separation: Mapped movement to WASD (world-space relative) and camera controls to Arrow Keys to provide a polished, professional platforming feel.
Key Engineering Challenges
	1	Physics Jitter: Resolved by moving camera calculations to LateUpdate, ensuring the target's position is fully updated before the camera renders.
	2	Code Scalability: Used Inheritance so that adding a new "animal" only requires extending the Host class and overriding specific movement methods, keeping the core logic "O" (Open/Closed) from SOLID principles.
Controls
	•	WASD: Move Character.
	•	Arrow Keys (Left/Right): Orbit Camera.
	•	E: Launch Hat (Aiming is camera-forward based).
	•	Space: Action (e.g., Jump for the Frog).
