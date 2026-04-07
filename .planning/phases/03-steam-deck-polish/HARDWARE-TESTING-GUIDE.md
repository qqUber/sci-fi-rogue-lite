# Hardware Testing Guide - Steam Deck Verification

**Version:** 1.0
**Created:** 2026-04-07
**Phase:** 03-steam-deck-polish
**Requirements:** TEST-001, TEST-002, TEST-003

---

## Overview

This guide establishes the weekly hardware testing workflow for verifying game performance on Steam Deck. The Sci-Fi Rogue Lite targets 60fps with 30fps minimum, 2+ hour battery life, and no thermal throttling during sustained gameplay. These targets can only be verified on actual Steam Deck hardware—no simulation can replace real device testing.

**Testing Frequency:** Weekly (every 7 days during active development)
**Duration:** 2-3 hours per session
**Hardware Required:** Steam Deck (LCD or OLED model)

---

## 1. Prerequisites

Before beginning hardware testing, ensure the following are available:

### 1.1 Hardware Requirements

- [ ] **Steam Deck device** (personal, borrowed, or rented)
  - Valve dev loan program: https://partner.steamgames.com/doc/gettingstarted/valve_resources
  - Personal device setup
  - Rental services (if needed)
- [ ] **Development PC** with Unity 6.3 LTS installed
- [ ] **Network router** for Deck-PC communication

### 1.2 Software Requirements

- [ ] Unity 6.3 LTS (Editor)
- [ ] Steam client running on Deck
- [ ] Unity Profiler module enabled
- [ ] Game build for Steam Deck target

### 1.3 Network Setup

1. Connect Steam Deck and development PC to the same local network
2. Note the Deck's IP address: `Settings > Network > (active connection) > IP Address`
3. Ensure firewall allows Unity Profiler connection (port 55000)

### 1.4 Build Configuration

Before testing, verify build settings:
- **Platform:** Standalone Linux (Steam Deck uses SteamOS)
- **Architecture:** x86_64
- **Target Resolution:** 1280x800 (native Deck resolution)
- **Quality Preset:** Battery Saver (30fps cap, Quality Level 2, render scale 0.7)

---

## 2. Weekly Profiling Workflow (TEST-001)

### 2.1 Build and Deploy

**Step 1: Create Development Build**
```
Unity Editor > File > Build Settings
- Platform: Standalone Linux
- Architecture: x86_64
- Development Build: ✓ Checked
- Profiling: ✓ Checked (required for network profiler)
- Build Path: [project]/Builds/SteamDeck/
```

**Step 2: Transfer to Steam Deck**
1. Connect Deck to PC via USB or transfer over network
2. Copy build folder to: `/home/deck/Games/SciFiRogueLite/`
3. Set executable permissions: `chmod +x SciFiRogueLite.x86_64`

**Step 3: Launch Game on Deck**
1. Open Steam on Deck
2. Add non-Steam game: `/home/deck/Games/SciFiRogueLite/SciFiRogueLite.x86_64`
3. Launch in Gaming Mode (not Desktop Mode)

### 2.2 Connect Unity Profiler

**Step 1: Open Profiler**
```
Unity Editor > Window > Analysis > Profiler
```

**Step 2: Add Profiler by IP**
1. Click "Add Profiler" button (bottom of Profiler window)
2. Select "Add Profiler by IP"
3. Enter Deck's IP address (from Section 1.3)
4. Click "Connect"

**Step 3: Configure Profiler Modules**
Enable these modules for comprehensive analysis:
- [ ] CPU Usage
- [ ] GPU Usage
- [ ] Memory
- [ ] Rendering
- [ ] Audio
- [ ] Physics

**Step 4: Set Recording Options**
- Record: 300 frames (5 seconds at 60fps)
- Clear on play: ✓

### 2.3 Gameplay Testing Protocol

Play through **3 full combat encounters** (10-20 minutes each):

**Encounter 1: Normal Gameplay**
- Explore procedurally generated level
- Engage 2-3 enemy waves
- Collect resources, open chests
- Duration: 10-15 minutes
- Record FPS range during exploration and light combat

**Encounter 2: Intense Combat**
- Trigger high-density enemy spawn (6+ enemies)
- Use all weapon types with particle effects
- Activate boss fight if available
- Duration: 15-20 minutes
- Record FPS drops during peak action

**Encounter 3: Boss Fight**
- Enter boss arena
- Complete all boss phases
- Document sustained performance during mechanics
- Duration: 10-15 minutes
- Record FPS stability during complex boss patterns

### 2.4 Metrics to Record

For each encounter, document:

| Metric | Target | Actual | Notes |
|--------|--------|--------|-------|
| FPS Average | 55-60 | ___ | Record from PerformanceMonitor |
| FPS Minimum | >30 | ___ | Lowest during encounter |
| FPS Maximum | 60 | ___ | Should not exceed cap |
| GPU Time | <16.67ms | ___ | Per-frame GPU cost |
| CPU Time | <16.67ms | ___ | Per-frame CPU cost |
| Memory Usage | <2GB | ___ | Total allocated |
| Draw Calls | <500 | ___ | Render thread efficiency |

### 2.5 Document Findings

Create entry in `TESTING-LOG.md`:
```markdown
## Week [N] - [DATE]

**Build Version:** [commit hash]
**Deck Model:** [LCD/OLED]
**Unity Version:** 6.3.x

### Encounter 1: Normal Gameplay
- FPS: [average] / [min] / [max]
- Frame Time: [avg ms]
- GPU Time: [ms]
- Memory: [MB]
- Observations: [free-form notes]

### Encounter 2: Intense Combat
- FPS: [average] / [min] / [max]
- Frame Time: [avg ms]
- GPU Time: [ms]
- Memory: [MB]
- Observations: [free-form notes]

### Encounter 3: Boss Fight
- FPS: [average] / [min] / [max]
- Frame Time: [avg ms]
- GPU Time: [ms]
- Memory: [MB]
- Observations: [free-form notes]

### Regressions vs Last Week
- [Document any performance drops]

### Action Items
- [List optimizations needed]
```

---

## 3. Battery Life Test (TEST-002)

### 3.1 Test Setup

**Battery Test Conditions:**
- [ ] Full charge to 100%
- [ ] Settings: **Battery Saver Preset**
  - 30fps cap (frame rate limiter)
  - Quality Level 2 (medium)
  - Render scale: 0.7 (70% of native)
  - VFX quality: Medium
  - Shadows: Low
- [ ] Screen brightness: 50%
- [ ] Wi-Fi: Disabled (unless testing network features)
- [ ] Ambient temperature: 20-25°C (68-77°F)

### 3.2 Test Procedure

**Step 1: Start BatteryProfiler**
- BatteryProfiler component logs battery metrics automatically
- Logs written to: `/home/deck/.config/unity3d/[company]/[game]/battery_log.txt`
- Log interval: 60 seconds (configurable in BatteryProfiler.cs)

**Step 2: Begin Gameplay Session**
1. Launch game from full charge (100%)
2. Play continuously until battery reaches 15%
3. Document start time and end time
4. Calculate total playtime: `End Time - Start Time`

**Step 3: Extract Battery Metrics**
```bash
# On Deck, retrieve battery log
cat /home/deck/.config/unity3d/SciFiRogueLite/SciFiRogueLite/battery_log.txt
```

**Sample log format:**
```
2026-04-07 10:00:00 | Battery: 100% | Status: Discharging | Discharge Rate: 15%/hr
2026-04-07 10:01:00 | Battery: 99% | Status: Discharging | Discharge Rate: 15%/hr
2026-04-07 10:02:00 | Battery: 98% | Status: Discharging | Discharge Rate: 16%/hr
```

### 3.3 Success Criteria

- **Target:** 2+ hours of gameplay from 100% to 15%
- **Acceptable:** 1.5-2 hours (needs optimization)
- **Fail:** <1.5 hours (critical optimization required)

### 3.4 Optimization Levers

If battery life is below target:

| Lever | Setting | Impact |
|-------|---------|--------|
| Frame Rate | 30fps cap | Reduces GPU work by ~40% |
| Render Scale | 0.6-0.7 | Reduces pixel fill by 30-40% |
| Quality Level | Level 1-2 | Reduces shader complexity |
| VFX Budget | 30-40 particles | Limits particle system overhead |
| Shadows | Off/Low | Removes shadow map rendering |

---

## 4. Thermal Testing (TEST-003)

### 4.1 Test Setup

**Thermal Test Conditions:**
- [ ] Play for 30+ minutes of intense combat
- [ ] Include boss fights and multi-enemy waves
- [ ] Document ambient temperature
- [ ] Monitor FPS for thermal throttling patterns

### 4.2 Throttling Detection

**Automatic Detection (ThermalMonitor.cs):**
- ThermalMonitor tracks FPS patterns
- Logs thermal events to: `thermal_log.txt`
- Thresholds:
  - Normal: FPS > 45 sustained
  - Warning: FPS 30-45 sustained (5+ seconds)
  - Throttling: FPS < 30 for 5+ seconds
  - Critical: FPS < 20 for 5+ seconds

**Manual Observation:**
- Check Deck back temperature: "warm but holdable" is acceptable
- "Hot to touch" indicates thermal concern
- Fan noise level: loud fan + FPS drops = throttling

### 4.3 Test Procedure

**Step 1: Start ThermalMonitor**
- ThermalMonitor component tracks FPS-based thermal state
- Logs written to: `/home/deck/.config/unity3d/[company]/[game]/thermal_log.txt`

**Step 2: Play Intense Combat Session**
- Duration: 30+ minutes
- Content: Boss fights, wave survival, particle-heavy combat
- Document FPS stability during session

**Step 3: Monitor for Throttling Patterns**
```bash
# On Deck, monitor thermal log in real-time
tail -f /home/deck/.config/unity3d/SciFiRogueLite/SciFiRogueLite/thermal_log.txt
```

**Sample log format:**
```
2026-04-07 14:00:00 | Thermal State: Normal | FPS: 58.2 | Duration: 0s
2026-04-07 14:05:00 | Thermal State: Warning | FPS: 35.1 | Duration: 300s
2026-04-07 14:10:00 | Thermal State: Throttling | FPS: 24.8 | Duration: 600s
```

### 4.4 Success Criteria

- [ ] No thermal throttling events (FPS < 30 for 5+ seconds)
- [ ] Deck back temperature: "warm but holdable"
- [ ] Fan noise: audible but not excessive
- [ ] FPS stable during 30-minute intense session

### 4.5 Mitigation Strategies

If thermal throttling detected:

| Strategy | Implementation | Impact |
|----------|----------------|--------|
| Reduce render scale | Lower to 0.6 | -20% GPU thermal load |
| Cap frame rate | 45fps target | Reduces sustained GPU usage |
| Reduce VFX budget | 30 particles max | Limits particle system CPU |
| Simplify shaders | Quality Level 1 | Reduces GPU shader overhead |
| Add thermal breaks | Rest periods between waves | Allows passive cooling |

---

## 5. Test Scenarios

### 5.1 Scenario A: Normal Gameplay

**Description:** Exploration + light combat
**Duration:** 10-15 minutes
**Activities:**
- Walk through procedurally generated level
- Engage 1-2 enemy spawns
- Collect resources, open chests
- Minimal particle effects
- No boss encounters

**Expected Performance:**
- FPS: 60fps stable
- Battery drain: 12-15%/hr
- Thermal: Normal

### 5.2 Scenario B: Intense Combat

**Description:** High-density combat with particle effects
**Duration:** 15-20 minutes
**Activities:**
- Trigger 4-6 enemy waves
- Use all weapon types
- Activate multiple VFX simultaneously
- Particle-heavy explosions
- Sustained GPU load

**Expected Performance:**
- FPS: 55-60fps (may dip to 45 during peaks)
- Battery drain: 18-22%/hr
- Thermal: Warning (35-45 FPS range OK)

### 5.3 Scenario C: Boss Fight

**Description:** Sustained high-intensity encounter
**Duration:** 10-15 minutes
**Activities:**
- Enter boss arena
- Complete all boss phases
- Complex attack patterns
- High VFX density
- Sustained CPU + GPU load

**Expected Performance:**
- FPS: 55-60fps stable
- Battery drain: 15-18%/hr
- Thermal: Normal to Warning

### 5.4 Scenario D: Menu/UI-Heavy Sections

**Description:** Non-gameplay UI interactions
**Duration:** 5-10 minutes
**Activities:**
- Navigate menu screens
- Inventory management
- Settings changes
- Map/relic screens
- Minimal gameplay rendering

**Expected Performance:**
- FPS: 60fps stable
- Battery drain: 8-10%/hr
- Thermal: Normal

---

## 6. Reporting Format

### 6.1 Weekly Test Report Template

```markdown
# Steam Deck Test Report - Week [N]

**Date:** [YYYY-MM-DD]
**Tester:** [Name]
**Build Version:** [commit hash]
**Deck Model:** [LCD/OLED, Storage size]

## Test Environment
- Unity Version: 6.3.x
- Ambient Temperature: [°C]
- Session Duration: [minutes]
- Battery Start: [X]%
- Battery End: [Y]%

## Performance Results

### Scenario A: Normal Gameplay
| Metric | Target | Actual | Pass/Fail |
|--------|--------|--------|-----------|
| FPS Average | 60 | ___ | ✓/✗ |
| FPS Minimum | >30 | ___ | ✓/✗ |
| GPU Time | <16ms | ___ | ✓/✗ |

### Scenario B: Intense Combat
| Metric | Target | Actual | Pass/Fail |
|--------|--------|--------|-----------|
| FPS Average | 55 | ___ | ✓/✗ |
| FPS Minimum | >30 | ___ | ✓/✗ |
| GPU Time | <18ms | ___ | ✓/✗ |

### Scenario C: Boss Fight
| Metric | Target | Actual | Pass/Fail |
|--------|--------|--------|-----------|
| FPS Average | 55 | ___ | ✓/✗ |
| FPS Minimum | >30 | ___ | ✓/✗ |
| GPU Time | <18ms | ___ | ✓/✗ |

## Battery Life Test
- Playtime: [X] hours [Y] minutes
- Discharge Rate: [Z]%/hr
- Target Met: ✓/✗

## Thermal Test
- Throttling Events: [count]
- Peak Thermal State: [Normal/Warning/Throttling]
- Back Temperature: [subjective observation]
- Target Met: ✓/✗

## Regressions vs Previous Week
- [List any performance drops or new issues]

## Issues Found
- [ID]: [Description]
- [ID]: [Description]

## Action Items
- [ ] [Optimization needed]
- [ ] [Bug to fix]

## Overall Status
- [ ] PASS - All targets met
- [ ] CONDITIONAL - Minor issues, acceptable for now
- [ ] FAIL - Critical issues requiring immediate attention
```

### 6.2 Testing Log File Location

All logs stored on Steam Deck at:
```
/home/deck/.config/unity3d/SciFiRogueLite/SciFiRogueLite/
├── performance_log.txt     (from PerformanceMonitor.cs)
├── battery_log.txt         (from BatteryProfiler.cs)
└── thermal_log.txt         (from ThermalMonitor.cs)
```

Transfer logs to development PC after each session for analysis.

---

## 7. Success Criteria Summary

### TEST-001: Weekly Profiling ✓
- [ ] Unity Profiler connected to Deck over network
- [ ] 3 full encounters profiled (10-20 min each)
- [ ] FPS, GPU, CPU, Memory metrics recorded
- [ ] Findings documented in TESTING-LOG.md

### TEST-002: Battery Life ✓
- [ ] 2+ hours gameplay at Battery Saver preset
- [ ] BatteryProfiler logs discharge rate
- [ ] Optimization plan if <2 hours

### TEST-003: Thermal Performance ✓
- [ ] No thermal throttling (FPS < 30 for 5+ seconds)
- [ ] Deck back temperature "warm but holdable"
- [ ] ThermalMonitor logs thermal state
- [ ] 30+ minute intense combat session

---

## Appendix A: Quick Reference

### Unity Profiler Connection
```
Window > Analysis > Profiler
Click "Add Profiler" > "Add Profiler by IP"
Enter Deck IP: [xxx.xxx.xxx.xxx]
Port: 55000 (default)
```

### Battery Saver Preset
```
Frame Rate: 30fps cap
Quality Level: 2 (Medium)
Render Scale: 0.7 (70%)
VFX Budget: 40 particles
Shadows: Low
```

### Performance Targets
```
Target FPS: 60fps
Minimum FPS: 30fps
Battery Life: 2+ hours
GPU Time: <16.67ms per frame
Draw Calls: <500
```

---

## Appendix B: Troubleshooting

### Profiler Won't Connect
- Verify Deck and PC on same network
- Check firewall allows port 55000
- Ensure game launched with "Development Build" checked
- Try restarting Unity Editor

### Battery Life Below Target
- Enable 30fps cap
- Lower render scale to 0.6
- Reduce quality level
- Disable unnecessary VFX

### Thermal Throttling Detected
- Add thermal breaks between waves
- Reduce particle budget
- Lower render scale
- Implement dynamic resolution scaling

---

*Document Version: 1.0*
*Last Updated: 2026-04-07*
*Maintained by: Phase 03-steam-deck-polish*
