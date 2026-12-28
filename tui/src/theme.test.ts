import { describe, expect, test } from "bun:test";
import { getTheme } from "./theme";

describe("getTheme", () => {
  test("returns the dark palette by default", () => {
    const theme = getTheme("dark");
    expect(theme.bg).toBe("#0D1117");
    expect(theme.panel).toBe("#161B22");
    expect(theme.accent).toBe("#58A6FF");
  });

  test("returns the light palette when requested", () => {
    const theme = getTheme("light");
    expect(theme.bg).toBe("#F6F8FA");
    expect(theme.fg).toBe("#1F2328");
    expect(theme.select).toBe("#0969DA");
  });
});
