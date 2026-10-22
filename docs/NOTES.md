# Developer Notes

## Overview

Solana Alpenglow Tracker is a desktop dashboard for monitoring the Alpenglow upgrade status on Solana mainnet. Alpenglow was activated on mainnet on October 21, 2026. The upgrade replaces TowerBFT with off-chain voting using BLS signatures. The protocol target for finalization time is 150 milliseconds. Early mainnet data shows approximately 6.6 seconds.

## Architecture

- `MainWindow.xaml` / `MainWindow.xaml.cs` — WPF UI with two tabs: Dashboard and History.
- `RpcClient.cs` — Solana JSON-RPC client using HttpClient with JSON serialization.
- `PerformanceMonitor.cs` — Finality estimation and history tracking.
- `Settings.cs` — JSON configuration persistence.

## Alpenglow Upgrade

Alpenglow is a Solana protocol upgrade that changed the consensus mechanism:
- Replaced TowerBFT with off-chain voting via BLS signatures.
- Finalization target: 150 milliseconds (protocol target).
- Early mainnet observations: approximately 6.6 seconds.
- Activation date: October 21, 2026.

## RPC Endpoint

The default RPC endpoint is `https://api.mainnet-beta.solana.com`. If you encounter rate limiting, update the endpoint in `Settings.cs` or through the application settings UI.

## Known Limitations

- Public RPC endpoints may be slow or rate-limited.
- Finality estimation accuracy is approximate without direct access to validator voting data.
- No private keys, transactions, or wallet access is required or used.