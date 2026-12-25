/** Options for `mindattic-electron` (build, dev, release); everything left out is the kit's default. */
export default {
  appName: "IdeaCms",
  main: { bundle: [/^@mindattic\//] },
  builder: {
    appId: "com.mindattic.ideacms.electron",
    icon: "../../assets/ideas.ico",
    config: { productName: "IdeaCms.Electron", executableName: "IdeaCms.Electron" },
  },
};
