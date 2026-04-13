# VR Motion Sickness Reduction Demo

This project is a Unity XR research/demo app that explores ways to reduce VR motion sickness during artificial locomotion.

The main comfort strategy used here is a tunneling effect: when the player moves, the visible central area stays clear while the outer field of view becomes darker, narrower, or blurrier. Reducing peripheral motion can help lower discomfort in VR.

## Project Goal

The purpose of this project is to compare different comfort techniques in multiple VR scenes, especially:

- dynamic vignette / tunneling
- radial tunnel blur
- depth-of-field style blur
- simple movement-triggered blur

The project is set up as a demo/research prototype rather than a polished product. It includes several scenes for trying different comfort setups in open and closed environments.

## Tech Stack

- Unity `2022.3.22f1`
- Universal Render Pipeline (URP)
- OpenXR
- XR Interaction Toolkit

## How It Works

Most of the comfort systems follow the same pattern:

1. Track the player's movement speed.
2. Detect when the player starts or stops moving.
3. Increase the comfort effect while moving.
4. Reduce or disable the effect when movement stops.

Depending on the scene or script, the effect may:

- tighten the visible center aperture
- darken the edges with a vignette
- blur the outer region of the screen
- adjust depth of field based on speed

## Scenes

The build settings currently include these scenes:

- `LandingScene`: entry/menu scene
- `TrainingScene`: likely onboarding or practice scene
- `EffectChooseScene`: scene selection / effect selection screen
- `Terrain`: open environment test scene
- `OpenSceneWithBlur`: open scene configured for blur testing
- `Closed_Blur`: closed environment blur test
- `Closed_VigNor`: closed environment vignette test

This structure suggests the app is meant for comparing comfort effects across different spatial conditions, such as open vs. closed spaces.

## Main Comfort Systems

### 1. Dynamic Tunneling / Vignette

The most important comfort behavior appears in [`Assets/DynamicMoveProvider.cs`](Assets/DynamicMoveProvider.cs).

This script extends XR Interaction Toolkit locomotion and:

- applies gradual acceleration for movement
- computes movement relative to the head or controller
- updates the tunneling vignette aperture as speed increases
- optionally exposes a UI slider override for the aperture

This is the clearest implementation of the "reduce peripheral motion while moving" idea.

Related scene-based vignette control also appears in:

- [`Assets/Scripts_Scene/VignetteController.cs`](Assets/Scripts_Scene/VignetteController.cs)
- [`Assets/Scripts_Scene/VignetteSceneInitialiser.cs`](Assets/Scripts_Scene/VignetteSceneInitialiser.cs)
- [`Assets/Scripts_Scene/ClosedVigSceneInitializer.cs`](Assets/Scripts_Scene/ClosedVigSceneInitializer.cs)

### 2. Tunnel Blur

[`Assets/myShader/TunnelBlurController.cs`](Assets/myShader/TunnelBlurController.cs) adjusts blur strength and tunnel radius based on movement speed.

Related shader assets are in:

- [`Assets/myShader/RadialTunnelBlur.shader`](Assets/myShader/RadialTunnelBlur.shader)
- [`Assets/myShader/RadialTunnelBlurFeature.cs`](Assets/myShader/RadialTunnelBlurFeature.cs)

This version uses blur instead of only darkening the periphery.

### 3. Depth of Field Blur

[`Assets/DynamicApertureController.cs`](Assets/DynamicApertureController.cs) modifies URP Depth of Field aperture according to player speed.

Faster movement increases blur intensity, creating another motion comfort variation to test.

### 4. Movement-Triggered Blur On/Off

[`Assets/DynamicBlurController.cs`](Assets/DynamicBlurController.cs) enables or disables a blur volume depending on whether the player is moving.

This is a simpler binary version of the effect compared to the speed-scaled systems above.

## Scene Loading / Comparison Flow

Several scripts suggest the user flow is:

1. Start in `LandingScene`
2. Move to `TrainingScene`
3. Open `EffectChooseScene`
4. Launch one of the test scenes with a selected comfort mode

Useful scene-loading scripts:

- [`Assets/LoadLandingScene.cs`](Assets/LoadLandingScene.cs)
- [`Assets/LoadTrainingScene.cs`](Assets/LoadTrainingScene.cs)
- [`Assets/LoadEffectChooseScene.cs`](Assets/LoadEffectChooseScene.cs)
- [`Assets/Scripts_Scene/OpenSceneWithVignette.cs`](Assets/Scripts_Scene/OpenSceneWithVignette.cs)
- [`Assets/Scripts_Scene/OpenSceneWithBlur.cs`](Assets/Scripts_Scene/OpenSceneWithBlur.cs)
- [`Assets/Scripts_Scene/ClosedSceneWithVig.cs`](Assets/Scripts_Scene/ClosedSceneWithVig.cs)
- [`Assets/Scripts_Scene/ClosedSceneWithBlur.cs`](Assets/Scripts_Scene/ClosedSceneWithBlur.cs)

These scripts use simple flags to load scenes with or without a comfort effect enabled.

## Project Structure

High-level folders worth paying attention to:

- `Assets/Scenes`: Unity scenes used in the demo
- `Assets/Scripts_Scene`: scene-specific logic and effect toggles
- `Assets/myShader`: custom tunneling blur shader and controller scripts
- `Assets/XR`: XR/OpenXR settings
- `Packages/manifest.json`: package dependencies

The repository also contains imported environment assets, shaders, models, and Unity-generated files used to support the demo scenes.

## Running the Project

1. Open the project in Unity Hub with Unity `2022.3.22f1`.
2. Let Unity import the project packages.
3. Open `LandingScene` from `Assets/Scenes`.
4. Enter Play mode or build to a compatible XR device/runtime.

## Notes

- This repository looks like a prototype/research build, so some systems may be experimental or partially duplicated.
- There are multiple comfort implementations in parallel, likely because the project is comparing methods rather than standardizing on one final solution.
- The tunneling approach is the central idea of the project.

## Summary

This project is a VR locomotion comfort demo that investigates whether dynamically reducing peripheral visual motion through tunneling, vignette, and blur effects can make VR movement more comfortable and reduce motion sickness.
