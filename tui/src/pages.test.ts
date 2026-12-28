import { describe, expect, test } from "bun:test";
import { PAGES } from "./pages";

describe("PAGES", () => {
  test("defines 10 pages in F1..F10 order", () => {
    expect(PAGES.length).toBe(10);
    expect(PAGES.map((p) => p.hotkey)).toEqual([
      "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10",
    ]);
    expect(PAGES[0].title).toBe("Aide");
    expect(PAGES[9].title).toBe("Toutes les commandes");
  });
});
