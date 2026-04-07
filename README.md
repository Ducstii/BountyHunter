# Bounty Hunter

A plugin for SCP: Secret Laboratory that adds a bounty system. At the start of every round, a random player is selected as the bounty target.

## Features

- A random player is chosen as the bounty target each round
- All players are notified at round start who the bounty is and what the reward is
- The killer receives all configured reward items upon collecting the bounty

## Installation

1. Build the project or download the latest release `.dll`
2. Place the `.dll` in your server's `LabAPI/plugins/{port}` folder
3. Start the server once to generate the config file

## Configuration

Located in `LabAPI/configs/` under `bounty_hunter.yml`.

| Option  | Default | Description |
|---|-|---|
| `is_enabled` | `true` | Enable or disable the plugin |
| `reward_items` | `["Medkit"]` | Items given to the bounty killer. Accepts item names or IDs |

### Example Config

```yaml
is_enabled: true
reward_items:
  - Medkit
  - KeycardO5
  - 29
```


## Commands

| Command | Aliases | Type         | Description |
|---|---|--------------|---|
| `RedoBounty` | `RB` | Remote Admin | Reassigns the bounty to a new random player |
| `Clearbounty` | `CB` | Remote Admin | Clears the bounty. |

## Author

Ducstii