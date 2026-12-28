export interface PageDef {
  title: string;
  icon: string;
  hotkey: string;
}

export const PAGES: PageDef[] = [
  { title: "Aide", icon: "📖", hotkey: "F1" },
  { title: "Nouveau projet", icon: "✨", hotkey: "F2" },
  { title: "Stack fullstack", icon: "🧱", hotkey: "F3" },
  { title: "Ajouter", icon: "➕", hotkey: "F4" },
  { title: "Templates", icon: "📋", hotkey: "F5" },
  { title: "Diagnostic", icon: "🔍", hotkey: "F6" },
  { title: "Projet", icon: "📁", hotkey: "F7" },
  { title: "Assistant IA", icon: "🤖", hotkey: "F8" },
  { title: "Configuration", icon: "⚙️", hotkey: "F9" },
  { title: "Toutes les commandes", icon: "⌨️", hotkey: "F10" },
];
