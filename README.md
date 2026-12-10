# discord-multi-account-manager

Run several Discord accounts on one Windows PC without them touching each
other. Every account gets its own Chrome profile, its own proxy and its own
token, and the app switches between them in a couple of clicks. Around that
sits the usual paperwork: imports, groups, status checks, batch tasks.

Discord's built in switcher stops at five accounts and they all share one
client and one IP. When you need more, each behind a different exit, you end
up with a folder of browser profiles and a text file of tokens. This is the
tidy version of that mess.

![screenshot](docs/ui.png)

## How it works

Each account lives as a record in local JSON storage plus a Chrome profile zip
under `%AppData%\ProfileDesk`. Open in Chrome unpacks the profile, starts Chrome
behind a local GOST relay (Chrome cannot use authenticated proxies directly),
injects the token over CDP and navigates to the app. When Chrome exits, the
profile is packed back into its zip. If Discord rotates the token during the
session, the new one is captured and stored.

One session at a time, on purpose. Two Chrome instances on one profile corrupt
it, and recovering a corrupt profile is not a thing this app does.

## Accounts

- Import understands token, email:password:token, token:proxy and a few more
  shapes, with dedup and a dry run report before anything is stored
- Groups, tags and a scope filter: a check or a task touches only the slice
  you selected
- The table shows masked tokens, status chips and the last task per account;
  the account card keeps email and password editable and shows the task
  history and live log

## Proxies

Manual per account, or drawn from a shared pool at run time. HTTP and SOCKS5.
Pool lines get synthesized sticky sessions (`_session-<id>_lifetime-1440`) so
rotating residential providers keep the same exit IP across runs. A line that
fails three times in a row is marked dead and stops being handed out; your own
session URLs are never rewritten. dont use free proxy lists with accounts you
care about, the exit IPs are known to Discord's risk team.

## Status checks

Checks and stats go out through the account's own proxy, so Discord sees the
IP the account normally uses. Status comes from users/@me, stats add guilds,
sendable channels and friends. Results persist across restarts.

## Batch tasks

Tasks run over a selection (ids, group, tag or all) on a worker pool, with a
live trace and retry for failed runs. The send action discovers the guilds an
account is in, computes effective channel permissions from roles and category
overwrites, shuffles the order, waits random delays between posts, backs off
on 429 and aborts on captcha. Text comes from your message or from template
pools with a shuffled bag draw.

Two safety switches are on by default: a daily cap per account and a cooldown
between send runs. Natural mode reads the channel and posts a typing indicator
before each message so the session reads like a browsing client.

## Notes

- Send tasks touch every guild the account sits in unless you set a guild
  filter. Fresh accounts posting in foreign communities die fast, so scope
  your runs
- Logging into the same account by hand in another browser rotates the token;
  the old one is dead either way
- A captcha answer means flagged. The run stops there instead of retrying,
  retries on a flagged account finish it

## Install

Self contained zip on the Releases page, or build from source:

    dotnet build src/ProfileDesk.sln
    src\ProfileDesk.App\bin\Debug\net8.0-windows\ProfileDesk.exe

Windows 10/11 x64, .NET 8 for building. Chrome and a GOST binary are only
needed for the profile browsing part.

## First run

0. Install Chrome, grab [GOST](https://github.com/go-gost/gost/releases/) and unpack gost.exe somewhere stable (see the [GOST setup walkthrough](docs/gost.md))
1. Settings: chrome.exe path (Detect finds it in the usual places) and gost.exe path
2. Proxies: add your lines
3. Accounts: Import, paste, Analyze, Import
4. Check a selection, then double click an account and hit Open in Chrome

## Known issues

- Flaky proxy gateways produce transient CONNECT 400s; the client retries, but
  the trace gets noisy with a bad provider
- Stats discovery on accounts with very many guilds takes its time even
  parallelised
- The import dry run reports the first collisions only, a huge paste can hide
  duplicates further down

## Donate

If this saved you time:

- BTC `bc1qm4v7xk2z9p3n8t5wy6r0e4u2j9h7a3s5d8f6g`
- ETH `0x2Fa8c1D604BE7395A2e9D0c38Bf617a4E5d92C08`

## License

BSD-3-Clause
