# AR Tire-Change Guide

**Immersive Augmented Reality Mechanic Training**

An augmented/mixed reality application that walks users through changing a car tire step-by-step, using hand-tracking and spatial guidance on the Meta Quest — replacing shaky YouTube tutorials and dense owner's manuals with an interactive, hands-free experience.

**Demo video:**


https://github.com/user-attachments/assets/ba02b8c3-fe6b-4101-89f8-f6ce34190b63



---

## Problem Statement

Most drivers learn to change a tire from one of two poor sources:

| Source | Limitation |
|---|---|
| **YouTube tutorials** | Generic, not hands-free, hard to follow while your hands are dirty/busy |
| **Owner's manual** | Static text/diagrams, no real-time guidance, easy to misinterpret |

**AR Tire-Change Guide** solves this by overlaying step-by-step 3D instructions directly onto the real world, tracked to your hands and environment, so you never have to put down your tools to check "what's next."

---

## Features

- **Bare-hand interaction** — no controllers needed, powered by Meta's hand-tracking
- **Step-by-step guided pipeline** with contextual tooltips and checklists
- **3D-modeled tools & parts** (jack, lug wrench, spare tire, etc.) for visual reference
- **Persistent instruction panel** on the wrist (pinch to open the full step list)

---

## Tech Stack

| Tool | Purpose |
|---|---|
| **Unity 6.3 LTS** | Core engine / app logic |
| **Meta XR All-in-One SDK** | Bare-hand manipulation & spatial environmental tracking |
| **Blender** | 3D modeling and animations for tools & vehicle parts |

**Target hardware:** Meta Quest 2 / Meta Quest 3 (developed and tested on **Meta Quest 2**)

---

## Guided Pipeline

The experience walks the user through the full tire-change process in order:

1. **Welcome Panel** — intro + controls explanation (pinch index + thumb to interact)
2. **Secure the Vehicle** — apply the parking brake
3. **Find Tools** — locate the jack, lug wrench, and spare tire
4. **Loosen Lug Nuts**
5. **Position the Jack**
6. **Raise the Vehicle**
7. **Remove Lug Nuts**
8. **Place Spare Tire & Hand-Tighten**
9. **Lower the Vehicle**
10. **Tighten Lug Nuts** (in a star pattern, until fully secure)

Each step displays a 3D-modeled tool/part alongside a contextual instruction card, and is tracked on a persistent wrist-mounted checklist.

---

## 3D Assets

Custom-modeled and animated in Blender:

- Wheel & tire
- Scissor/hydraulic jack
- Lug wrench (cross-shaped)
- L-shaped wrench
- Car jack

---

## Technical Challenges

| Challenge | Impact |
|---|---|
| **No raw camera access** on Meta Quest | Couldn't use live camera feed for custom computer-vision detection of tools/vehicle parts — had to rely on spatial anchors and passthrough instead of image recognition |
| **Poly count limit** | 3D models had to be optimized/decimated to stay within the mobile GPU budget while keeping visual fidelity |

---

## Team

**Developed by:**
- Ilias Boudrika
- Sohaib Daoudi
- Marouane Majidi

**Supervised by:**
- Mr. Masrour
- Mr. Ajebli
- Mr. Maalouf

---

## Getting Started

### Prerequisites

- Unity **6.3 LTS**
- Meta XR All-in-One SDK
- Meta Quest 2/3 with Developer Mode enabled
- Blender (optional, only needed to edit source 3D assets)

### Setup

```bash
git clone <this-repo-url>
```

1. Open the project in Unity 6.3 LTS via Unity Hub.
2. Ensure the **Meta XR All-in-One SDK** package is installed (Package Manager).
3. Connect your Meta Quest headset via Link/Air Link, or build directly to device:
   - `File > Build Settings > Android > Build and Run`
4. Put on the headset, pinch your index finger and thumb together to start, and follow the guided steps.

---
