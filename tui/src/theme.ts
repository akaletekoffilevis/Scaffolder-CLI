export interface Theme {
  bg: string;
  panel: string;
  fg: string;
  muted: string;
  accent: string;
  select: string;
  white: string;
}

const DARK: Theme = {
  bg: "#0D1117",
  panel: "#161B22",
  fg: "#C9D1D9",
  muted: "#8B949E",
  accent: "#58A6FF",
  select: "#1F6FEB",
  white: "#FFFFFF",
};

const LIGHT: Theme = {
  bg: "#F6F8FA",
  panel: "#FFFFFF",
  fg: "#1F2328",
  muted: "#656D76",
  accent: "#0969DA",
  select: "#0969DA",
  white: "#FFFFFF",
};

export function getTheme(name: string | undefined): Theme {
  return name === "light" ? LIGHT : DARK;
}
