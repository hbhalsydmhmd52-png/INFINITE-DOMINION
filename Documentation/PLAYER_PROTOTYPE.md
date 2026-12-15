# Player Prototype — Setup Guide

This is the first implementation slice for ELYSIUM-7. It provides basic third-person movement, a follow camera, a touch joystick component, and an interaction entry point. It is source code only; it has not yet been compiled or tested in Unity.

## 1. Create a test scene
1. Create a Unity 3D URP project and save a scene named `ElysiumPrototype`.
2. Add a Plane as temporary ground.
3. Create a Capsule named `Player` and add a CharacterController.
4. Add `ThirdPersonPlayerController` and `PlayerInteraction` to Player.
5. Add a Camera and `ThirdPersonCameraFollow` to the camera. Assign Player as Target.
6. Assign the camera Transform to the player's controller.

## 2. Add mobile joystick
1. Create a Canvas with a UI Image as the joystick background.
2. Add a child UI Image as the handle.
3. Add `VirtualJoystick` to the background.
4. Assign Background and Handle in the Inspector.
5. Assign the joystick component to Movement Joystick on Player.
6. Ensure the scene has an EventSystem and the Canvas has a Graphic Raycaster.

## 3. Add an interaction button
Create a UI Button and connect its OnClick event to Player → PlayerInteraction → TryInteract().
An object can be made interactable by adding a MonoBehaviour that implements `IPlayerInteractable`.

## 4. Important notes
- This is a minimal prototype, not a finished character controller.
- The joystick uses Unity UI EventSystem pointer events.
- If using the joystick, the controller reads joystick input; keyboard axes are only used when no joystick is assigned.
- Tune movement speed, gravity, camera offset, and interaction distance on a real Android device.
- Confirm the project's Unity version and Input settings before testing. No successful Unity compile or device test has been performed yet.
