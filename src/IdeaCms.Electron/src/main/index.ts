import { createApp } from "@mindattic/electron-main";

void createApp({
  name: "ideacms",
  title: "IdeaCms",
  logName: "IdeaCms",
  bridgeRole: "electron",
  window: { width: 1280, height: 860, minWidth: 720, minHeight: 480 },
  // The host is the IdeaCms website (src/IdeaCms.Blazor), which people also use in a browser. The app only connects to
  // one that is already running, found by its discovery file: it never starts one (no exe to locate), and
  // outlivesUi keeps quitting the app from shutting the website down.
  backend: {
    appName: "IdeaCms",
    locate: () => [],
    outlivesUi: true,
    // With nothing to start there is nothing to retry; each reconnect looks for a running host again.
    crashLoop: { maxRestarts: 0, windowMs: 60_000 },
  },
});
