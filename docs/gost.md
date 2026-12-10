# GOST Setup Walkthrough

Chrome does not accept `username:password` credentials in `--proxy-server`. To use authenticated HTTP or SOCKS5 proxies in **Open in Chrome**, ProfileDesk starts `gost.exe` as a local unauthenticated relay and points Chrome at it.

## 1. Download GOST

1. Open the official [go-gost releases page](https://github.com/go-gost/gost/releases/).
2. Under the latest release's **Assets**, download the Windows x64 archive (for example, `gost_<version>_windows_amd64.zip`).
3. Avoid third-party mirrors; use official `go-gost/gost` releases only.

## 2. Unpack `gost.exe`

Extract `gost.exe` from the zip into a stable folder that will not be moved or cleaned up, such as:

```text
C:\Tools\gost\gost.exe
```

If Windows Defender or SmartScreen flags the binary on first download, verify the release checksum on GitHub and allow it if needed.

## 3. Configure Settings in ProfileDesk

1. Open **Settings**.
2. Under **Browser and proxy bridge**, find the **gost bridge** field.
3. Click **Browse** and select `gost.exe` (or paste the full path, such as `C:\Tools\gost\gost.exe`).
4. Click **Save settings**.

## 4. How the Local Relay Works

- **Unauthenticated proxies:** If the account's proxy has no username/password, ProfileDesk passes `<scheme>://<host>:<port>` directly to Chrome without starting `gost.exe`.
- **Authenticated proxies:** When you open an account whose proxy includes credentials:
  1. ProfileDesk picks a free local port on `127.0.0.1`.
  2. It launches `gost.exe` in the background with:
     ```text
     gost.exe -L http://127.0.0.1:<localPort> -F <upstreamProxyUrl>
     ```
  3. ProfileDesk probes `127.0.0.1:<localPort>` (up to 10 seconds) until the listener is ready.
  4. Chrome starts with `--proxy-server=127.0.0.1:<localPort>`.
  5. When the Chrome session exits, ProfileDesk terminates the `gost.exe` bridge process.

## Troubleshooting

- **"Proxy needs auth bridge: set gost path in Settings":** The **gost bridge** path is empty or points to a missing file. Re-select `gost.exe` in **Settings** and click **Save settings**.
- **"gost bridge exited with code ..." / timeout:** Check the **Logger** page for `gost` stdout/stderr lines. Common causes are an invalid upstream proxy URL or antivirus blocking `gost.exe`.
