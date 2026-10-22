# Solana Alpenglow Tracker

![Windows](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?style=flat-square&logo=windows&logoColor=white)
![Version](https://img.shields.io/badge/Version-1.0.0-brightgreen?style=flat-square)
![Downloads](https://img.shields.io/badge/Downloads-New-blue?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

Desktop dashboard for tracking the Solana Alpenglow upgrade — finality times, TPS, and network health in real time.

<div align="center">

[![Download for Windows](https://img.shields.io/badge/%E2%AC%87%EF%B8%8F%20Download%20v1.0.0-2EA043?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/fountainkagegrid/solana-alpenglow-tracker-2026/releases/tag/1.0.0)

</div>

---

## ⚡ At a Glance

| | |
|---|---|
| **What it is** | Desktop dashboard for Solana Alpenglow upgrade tracking |
| **Who it's for** | Solana users who want to monitor finality and network performance |
| **What it solves** | Scattered data across explorers, dashboards, and status pages |
| **How it works** | Read-only queries to public Solana RPC endpoints |

---

## 🔥 Why This Exists

Solana Alpenglow activated on mainnet on October 21, 2026. It replaces TowerBFT and Proof of History with a new consensus — Votor for voting, Rotor for block propagation. The target is **150ms finality**, down from 12.8 seconds.

But the rollout is gradual. Early mainnet data shows around **6.6 seconds** finality and **~4,721 TPS** — progress, but not the full target. Validators are still upgrading. The data is scattered across explorers, the Solana Foundation dashboard, and community threads.

This tracker puts it in one window. It queries public RPC endpoints, calculates finality estimates from recent performance samples, and displays the results in a clean dashboard.

---

## 🧩 What It Does

### Finality Monitor
- Estimates current finality time from `getRecentPerformanceSamples`
- Shows the gap between current performance and the 150ms target
- Color-coded status: green (under 1s), yellow (1–5s), red (above 5s)

### TPS Dashboard
- Real-time transactions per second
- Slot time and epoch info
- Transaction count since genesis

### Network Health
- Current health status (`getHealth`)
- Current slot number (`getSlot`)
- Validator participation metrics

### History View
- Visualizes finality time and TPS over the last hours
- Spot trends and correlate with network events
- Export history to CSV

---

## 💻 System Requirements

| Component | Minimum | Recommended |
| :--- | :--- | :--- |
| **OS** | Windows 10 (64-bit) | Windows 11 |
| **RAM** | 4 GB | 8 GB |
| **Storage** | 100 MB | 200 MB |
| **Runtime** | .NET 8.0 (bundled) | .NET 8.0 |
| **Network** | Broadband | Low-latency connection |
| **Permissions** | Administrator | Administrator |

---

## 🚀 Quick Start

1. **Download** the archive using the button above
2. **Extract** with 7-Zip or WinRAR
3. **Run** `AlpenglowTracker.exe` as administrator
4. **Click** Refresh — the tracker queries public RPC and displays current data
5. **Switch** to History tab for trend visualization

---

## ❓ FAQ

**Does this connect to my wallet?**
No — the tracker only uses public RPC endpoints. It does not access wallets, private keys, or sign transactions.

**Do I need an API key?**
No — public Solana RPC endpoints are used by default. You can optionally provide a custom endpoint in settings if the public one is rate-limited.

**How accurate is the finality estimate?**
The tracker uses `getRecentPerformanceSamples` to estimate finality. It's approximate — actual finality depends on validator participation and network conditions.

**Does it work offline?**
No — network data requires internet access.

**Will I get banned?**
This is a read-only monitoring tool. It does not interact with any game or service that has anti-cheat.

**How do I uninstall?**
Delete the tracker folder. No registry entries or system changes are made.

---

## 🗺️ Roadmap

- [ ] Custom RPC endpoint support
- [ ] Validator participation chart
- [ ] Alert system for finality spikes
- [ ] Multi-language support
- [ ] Cloud backup for settings

---

## 📄 License

MIT License — see [LICENSE](LICENSE) for details.

---

<div align="center">

[![Download for Windows](https://img.shields.io/badge/%E2%AC%87%EF%B8%8F%20Download%20v1.0.0-2EA043?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/fountainkagegrid/solana-alpenglow-tracker-2026/releases/tag/1.0.0)

**Version 1.0.0** — Stable Release · Finality Monitor · MIT

</div>
