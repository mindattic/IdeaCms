import "@mindattic/electron-react/styles.css";
import "@mindattic/electron-shell/styles.css";
import { defineApp, mountApp } from "@mindattic/electron-shell";
import contract from "../../contract";
import { HomePage } from "./pages/HomePage";

// The navigation gets its pages with the screens; until then the home page says whether the host answers.
const app = defineApp({
  name: "IdeaCms",
  pages: [{ id: "home", title: "Home", path: "/", component: HomePage }],
});

mountApp(app, "#root", { contract, role: "electron" });
