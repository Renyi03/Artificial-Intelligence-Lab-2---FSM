# Artificial Intelligence Lab 2 - FSM

This repository is part of the **Artificial Intelligence course** at the  
**CITM (Center for Imaging and Multimedia Technology), Universitat Politècnica de Catalunya (UPC).**

Made by Clara Sanchez and Yin Ye

## Project Description
A Unity project for the Artificial Intelligence course. A thief waits for a police officer to move away from a treasure, then plans a robbery: it picks up a key or a lockpick, opens a locked door, steals the treasure and hides in the nearest refuge.

## Requirements
- Unity: 6000.2.9f1 (Unity 6.2)
- Packages: Behavior (version: 1.0.17) and AI Navigation.

## How to open
- Clone the repository or download it as a zip and extract it. Make sure you are on the correct branch.
- In Unity Hub, choose Add > Add project from disk and select the project folder.
- Open it with Unity 6000.2.9f1. The first import can take a few minutes.
- Open the scene FSM.
- Press Play.

## How to test
In order to test the situations with only a key, only a lockpick, door open, and no tools, toggle the following variables in the Blackboard from the Thief Behavior Graph, located in Assets > Behaviors folder.
- DoorOpen
- KeyAvailable
- PicklockAvailable

For further testing, all Blackboard variables can be edited from the Thief Game Object's Inspector window.
