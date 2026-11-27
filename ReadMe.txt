Assignment #02 - Combat System
==============================

Scene: Assets/Scenes/Assignment_02.unity
Unity version: 6000.3.26f1 (Unity 6.3 LTS)


HOW TO PLAY
-----------
- Arrow keys .......... walk (left / right / up / down)
- Left mouse click .... punch

Click inside the Game view once after pressing Play so it receives the keyboard and mouse.
The enemy walks to the player and attacks. Two punches (50 damage each) kill it.


WHAT IS IN THE PROJECT
----------------------
Player (PlayerController.cs)
- Starts with 100 health, walks with the arrow keys.
- Punches on left mouse click. The hit is detected by the "PunchHitbox" collider,
  which is turned on and off inside the punch animation (Player_Punch.anim).
- Punch deals 50 damage (PunchHitbox.cs).

Enemy (EnemyController.cs)
- Starts with 100 health, spawns at the "EnemySpawnPoint" object in the scene (GameManager.cs).
- Walks toward the player and attacks when the player is inside its range.
  The range is a trigger collider (OnTriggerEnter2D / OnTriggerExit2D).
- Waits 2 seconds between attacks, resumes chasing when the player leaves the range.
- Plays idle, punch, hurt and die animations.
- Cannot attack while hurt or dead. Getting hurt cancels the attack coroutine
  and resets its timer. IsAnimationFinished is used to detect the end of animations.

Enemy types (Prefab Variant)
- Enemy_Normal: 30 damage per attack.
- Enemy_Strong: Prefab Variant of Enemy_Normal - 60 damage per attack, tinted green.
- The GameManager randomly picks one of them when the game starts.

Health system (Health.cs)
- One shared script for the player and the enemy.
- Logs the new health value every time it changes and never drops below 0.

UI
- "You Won" / "You Lose" message (TextMeshPro) anchored to the center of the screen,
  so it stays centered on every screen size.

Bonus
- After dying, the enemy blinks for 1 second and disappears.
  (Uncheck "Blink And Disappear After Death" on the enemy prefab to see the
  base requirement instead: the dead enemy stays on the ground.)


EXTRAS (not required)
---------------------
- Player hurt animation: the player flashes white and flinches when hit (Player_Hurt.anim).
- When punching, the player turns toward the enemy and stands still until the swing ends,
  so the punch always swings at the enemy ("Face Enemy When Punching" on the player).
- The enemy stops next to the player at the same height, so the attacks visibly connect.


PROJECT STRUCTURE
-----------------
Assets/Animations/Player  - Player animations + Player.controller
Assets/Animations/Enemy   - Enemy animations + Enemy.controller
Assets/Prefabs            - Enemy_Normal, Enemy_Strong (variant)
Assets/Scenes             - Assignment_02
Assets/Scripts            - EnemyController, PlayerController, Health, PunchHitbox, GameManager
Assets/Hero Knight - Pixel Art, Assets/Bandits - Pixel Art - Asset Store packs used for the art
