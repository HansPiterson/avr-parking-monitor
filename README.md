# AVR Parking Monitor

A small end-to-end peripheral system on an ATmega8535: a button stands in for a vehicle
entry sensor, an LDR measures ambient light, and the microcontroller drives a 16x2 LCD and a
buzzer while streaming its state over UART to a Windows dashboard. Everything runs in a
Proteus simulation. It was built as the final project of the Peripheral Interface lab course
(Department of Computer Engineering, Faculty of Computer Science, Universitas Sriwijaya, 2026).

```mermaid
flowchart LR
  BTN[SENSOR button<br/>PC0] --> MCU
  RST[RESET button<br/>PC1] --> MCU
  LDR[LDR + 10k divider<br/>PA0 / ADC0] --> MCU
  MCU[ATmega8535<br/>8 MHz] --> LCD[LCD 16x2<br/>PORTB/PORTD]
  MCU --> BUZ[Buzzer<br/>PB0]
  MCU -- "UART 9600 8N1<br/>'vehicles,light'" --> COM[COMPIM / virtual COM]
  COM --> APP[C# WinForms<br/>dashboard]
```

## Behaviour

| Input | Effect |
|---|---|
| SENSOR press (PC0, debounced) | vehicle count +1, counted once per press |
| RESET press (PC1) | vehicle count back to 0 |
| LDR on ADC0 | light level as 0 to 100 % of full scale (10-bit ADC, Vref = AVCC) |

| Condition | LCD | Buzzer | Dashboard |
|---|---|---|---|
| count < 20 and light > 20 % | `Cars: n/20`, `LDR : x%` | off | `Normal` (green) |
| count >= 20 | `Cars: n FULL` | on | `BUZZER: LOT FULL` (red) |
| light <= 20 % | `LDR : x% DARK` | on | `BUZZER: TOO DARK` (red) |

Every 200 ms the firmware also sends one text line, `vehicles,light\r\n` (for example `7,64`).
The dashboard parses it, mirrors the buzzer logic with the same two thresholds and keeps a
time-stamped log of the last 100 frames. Lines that do not parse are ignored.

## Repository layout

```
hardware/
  parking_monitor_v1.c        firmware (CodeVisionAVR C)
  parking_monitor_v1.prj      CodeVisionAVR project: ATmega8535, 8 MHz, LCD library pins
  parking_monitor_v1.pdsprj   Proteus 8 schematic and simulation
monitor/
  ParkingMonitor.sln          Visual Studio solution
  ParkingMonitor/             C# WinForms app, .NET Framework 4.7.2
```

## Pin map

| Peripheral | Pins |
|---|---|
| LCD LM016L (4-bit) | RS = PB1, RW = PB2, E = PD2, D4 to D7 = PD4 to PD7 |
| SENSOR button | PC0, active low, external 10k pull-up |
| RESET button | PC1, active low, internal pull-up |
| Buzzer | PB0 |
| LDR divider | VCC to LDR to PA0 to 10k to GND (more light, higher reading) |
| UART | TX on PD1, 9600 baud, 8N1 (UBRRL = 51 at 8 MHz) |

## Build and run

1. Open `hardware/parking_monitor_v1.prj` in CodeVisionAVR (the course used 3.32 Evaluation)
   and build. The hex is written to `hardware/Debug/Exe/parking_monitor_v1.hex`, which is the
   program file the Proteus project already points to. The course build used 2,186 bytes,
   26.7 % of the 8 KB flash.
2. Open `hardware/parking_monitor_v1.pdsprj` in Proteus 8 (saved with 8.17) and start the
   simulation. The virtual terminal shows the serial frames.
3. To use the dashboard, pair COMPIM with a virtual null-modem port pair (for example com0com
   or VSPE), build `monitor/ParkingMonitor.sln` in Visual Studio, pick the other port of the
   pair and press Connect.

## Changes from the course submission

- Identifying text removed from the LCD splash screen, the dashboard title and the project files.
- Comments, identifiers and UI text translated from Indonesian to English.
- LCD strings shortened so each fits the 16-character line buffer. In the original, the line
  `LDR : 100%` plus padding was 17 characters and overran `char line[17]` by one byte.

The C# project compiles; the firmware edits are limited to strings, comments and names, but
the cleaned firmware has not been rebuilt in CodeVisionAVR yet.

## License

MIT, see [LICENSE](LICENSE).
