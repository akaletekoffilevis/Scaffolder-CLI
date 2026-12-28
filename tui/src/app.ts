import {
  BoxRenderable,
  SelectRenderable,
  SelectRenderableEvents,
  TextRenderable,
  type CliRenderer,
  type KeyEvent,
} from "@opentui/core";
import { getBin, getCommandLines, runCli, type CliResult } from "./bridge";
import { PAGES } from "./pages";
import { getTheme } from "./theme";

export interface AppOptions {
  themeName?: string;
  cwd?: string;
  cli?: (args: string[], cwd: string) => CliResult;
}

export interface ScaffolderApp {
  currentPage(): number;
  destroy(): void;
}

const PAGE_ARGS: string[][] = [
  ["--help"],
  ["new", "--help"],
  ["stack", "--help"],
  ["add", "--help"],
  ["new", "--list"],
  ["doctor"],
  ["project", "--help"],
  ["generate", "--help"],
  ["config", "--help"],
  ["commands"],
];

function pageContent(
  index: number,
  cli: (args: string[], cwd: string) => CliResult,
  cwd: string,
): string {
  try {
    if (index === 9) return getCommandLines().join("\n");
    const result = cli(PAGE_ARGS[index] ?? ["--help"], cwd);
    const text = (result.stdout || result.stderr).trim();
    return text || "Aucune sortie.";
  } catch (error) {
    return error instanceof Error ? error.message : String(error);
  }
}

export function mountApp(renderer: CliRenderer, options: AppOptions = {}): ScaffolderApp {
  const theme = getTheme(options.themeName ?? process.env.SCAFFOLDER_THEME);
  const cwd = options.cwd ?? process.env.SCAFFOLDER_CWD ?? process.cwd();
  const cli = options.cli ?? runCli;
  let activePage = 0;

  try {
    getBin();
  } catch {
    // En mode test sans host CLI, on laisse le renderer s'afficher.
  }

  const root = new BoxRenderable(renderer, {
    width: "100%",
    height: "100%",
    flexDirection: "column",
    backgroundColor: theme.bg,
  });

  const header = new TextRenderable(renderer, {
    content: " ◆ Scaffolder  ·  OpenTUI  ·  F1–F10 pages  ·  q quitter ",
    fg: theme.accent,
    height: 1,
  });

  const body = new BoxRenderable(renderer, {
    flexDirection: "row",
    flexGrow: 1,
    width: "100%",
  });

  const menuPanel = new BoxRenderable(renderer, {
    width: 32,
    height: "100%",
    title: " Menu ",
    border: true,
    borderStyle: "rounded",
    borderColor: theme.select,
    backgroundColor: theme.panel,
    paddingX: 1,
    paddingY: 1,
  });

  const menu = new SelectRenderable(renderer, {
    width: 28,
    height: 12,
    options: PAGES.map((p) => ({ name: `${p.icon} ${p.hotkey}  ${p.title}`, description: "" })),
    backgroundColor: theme.panel,
    textColor: theme.fg,
    selectedBackgroundColor: theme.select,
    selectedTextColor: theme.white,
    focusedBackgroundColor: theme.panel,
    showDescription: false,
    showScrollIndicator: true,
  });

  const contentPanel = new BoxRenderable(renderer, {
    flexGrow: 1,
    height: "100%",
    title: "  Aide  ",
    border: true,
    borderStyle: "rounded",
    borderColor: theme.select,
    backgroundColor: theme.bg,
    paddingX: 2,
    paddingY: 1,
  });

  const contentText = new TextRenderable(renderer, {
    content: "",
    fg: theme.fg,
  });

  const footer = new TextRenderable(renderer, {
    content: " ↑↓/F1–F10 naviguer  ·  Entrée sélectionner  ·  q quitter ",
    fg: theme.muted,
    height: 1,
  });

  function showPage(index: number): void {
    if (index < 0 || index >= PAGES.length) return;
    activePage = index;
    contentPanel.title = `  ${PAGES[index].title}  `;
    contentText.content = pageContent(index, cli, cwd);
  }

  menu.on(SelectRenderableEvents.SELECTION_CHANGED, (index: number) => {
    showPage(index);
  });
  menu.on(SelectRenderableEvents.ITEM_SELECTED, (index: number) => {
    showPage(index);
  });

  const onKeyPress = (key: KeyEvent) => {
    const name = key.name.toLowerCase();
    if (name === "q") {
      renderer.destroy();
      return;
    }
    const match = /^f(\d{1,2})$/.exec(name);
    if (match) {
      const index = Number(match[1]) - 1;
      if (index >= 0 && index < PAGES.length) {
        menu.setSelectedIndex(index);
        showPage(index);
        key.stopPropagation?.();
      }
    }
  };

  renderer.keyInput.on("keypress", onKeyPress);
  renderer.once("destroy", () => {
    renderer.keyInput.off("keypress", onKeyPress);
  });

  menuPanel.add(menu);
  contentPanel.add(contentText);
  body.add(menuPanel);
  body.add(contentPanel);
  root.add(header);
  root.add(body);
  root.add(footer);
  renderer.root.add(root);

  showPage(0);
  menu.focus();

  return {
    currentPage: () => activePage,
    destroy: () => renderer.destroy(),
  };
}
