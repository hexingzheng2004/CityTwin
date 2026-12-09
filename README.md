# CityTwin Digital Twin Simulation Demo

An interactive Unity digital twin prototype built to simulate a 3D urban environment with dynamic environmental control and user interface interaction.




## Demo Video
▶ [Watch the 64-second demo](【CityTwin-哔哩哔哩】 https://b23.tv/JofTcds)

## Overview
This personal project explores the concept of digital twin within a simplified city scene. Instead of a fully accurate urban simulation, the prototype focuses on real-time state switching, interactive control and visual feedback. It demonstrates how virtual environments can be designed for simulation and educational experimentation.

## Features
- **3D urban scene navigation** — free camera roaming to view the whole city layout
- **Weather management system** — real-time switching between sunny, cloudy and rainy states
- **Interactive UI panels** — buttons to trigger state changes and display scene information
- **Object state synchronization** — consistent visual updates across scene elements
- **Modular scripts** — separated logic for weather, UI and scene objects for easy maintenance

## Technical Highlights

| Area | Implementation |
|---|---|
| Weather transition | WeatherManager script controls lighting, skybox, particle effects sequentially |
| State management | Centralized state variables to keep environment effects synchronized |
| UI interaction | Event-driven UI that communicates with scene logic without tight coupling |
| Scene flow | Independent update modules to avoid conflicting environmental changes |

## Tech Stack
- **Engine:** Unity
- **Language:** C#
- **Version control:** Git / GitHub

## Getting Started
1. Clone the repository
   `git clone https://github.com/hexingzheng2004/CityTwin.git`
2. Open the project in Unity Hub
3. Load `Assets/Scenes/CityTwin.unity`
4. Enter Play mode to test weather and UI controls

## What I Learned
- Digital twin systems rely heavily on consistent state synchronization across components
- Modular script design makes it easier to extend and adjust environmental behaviours
- Visual storytelling and user control are critical for an intuitive interactive simulation

## Author
Xingzheng He — Computer Science, Zhejiang Wanli University
Contact: xingzheng_he@outlook.com
