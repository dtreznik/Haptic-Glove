# Haptic Glove – Wearable Hand Motion Tracking System

A custom-built wearable hand-tracking system designed to capture finger movements and translate them into real-time digital motion. Built using an ESP32, Hall-effect sensors, IMUs, custom circuit boards, and Unity integration.

## Overview

The Haptic Glove is a personal engineering project exploring the intersection of embedded systems, wearable technology, and human-computer interaction.

The current prototype tracks individual finger movements using a combination of magnetic sensing and inertial measurement. Sensor data is transmitted from an ESP32 to a Unity application, where custom C# scripts translate the incoming measurements into real-time virtual finger movements.

A demonstration of the glove can be found at https://youtube.com/shorts/P4UyUpAZBIU

## Features

- **Five-Finger Tracking:** Independently tracks the movement of all five fingers.
- **Hybrid Sensor System:** Combines Hall-effect sensors and IMUs to capture hand and finger motion.
- **Custom Electronics:** Incorporates nine individually soldered circuit boards designed to integrate the sensors and improve signal quality.
- **Wireless-Capable Microcontroller:** Uses an ESP32 for sensor acquisition and data processing.
- **Real-Time Unity Integration:** Streams sensor measurements over serial communication to a custom Unity environment.
- **Data Smoothing:** Uses linear interpolation (LERP) to reduce jitter and produce smoother virtual finger movement.

## Hardware

| Component | Purpose |
|---|---|
| ESP32 | Microcontroller and sensor data acquisition |
| Hall-effect sensors | Magnetic position sensing |
| IMUs | Inertial motion measurement |
| Custom PCBs | Sensor integration and signal conditioning |
| Glove assembly | Wearable sensor platform |

## Software

- C/C++ – ESP32 firmware and sensor communication
- C# – Unity integration and finger movement control
- Unity – Real-time visualization and virtual hand tracking
- Serial Communication – Transfers sensor measurements from the ESP32 to Unity

## System Architecture

1. **Data Acquisition:** Sensors measure finger movement and hand orientation.
2. **Microcontroller Processing:** The ESP32 reads sensor measurements.
3. **Serial Transmission:** Processed measurements are transmitted to a computer over a serial connection.
4. **Unity Integration:** Custom C# scripts parse incoming sensor data.
5. **Motion Visualization:** Individual finger movements are mapped to virtual finger articulation using interpolation.

## Unity Implementation

The Unity application uses custom C# scripts, including `fingerManager` and `bendFinger`, to process incoming sensor data and control the virtual hand.

The system uses:
- COM6 serial communication at 9600 baud.
- Comma-separated sensor measurements.
- Individual control logic for all five fingers.
- LERP-based interpolation for smoother movement.
- A reset command triggered by the `R` key.

## Current Development Status

**Completed:**
- ESP32-based sensor acquisition.
- Integration of Hall-effect sensors and IMUs.
- Five-finger motion tracking.
- Custom soldered sensor circuit boards.
- Serial communication with Unity.
- Real-time virtual hand articulation.

**Future Development:**
- Integrate physical haptic feedback actuators.
- Implement tactile feedback based on virtual interactions.
- Improve sensor calibration and tracking accuracy.
- Explore applications in virtual reality and remote interaction.

## Project Goals

The long-term goal is to develop a wearable interface that bridges physical hand movements and digital environments, eventually allowing users to both interact with virtual objects and receive physical feedback through the glove.

---

*Designed, engineered, and developed as an independent hardware/software integration project.*
