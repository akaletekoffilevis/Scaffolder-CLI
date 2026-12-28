import { describe, expect, test } from "bun:test";
import { KeyCodes, createTestRenderer } from "@opentui/core/testing";
import { mountApp } from "./app";

describe("Scaffolder OpenTUI app", () => {
  test("shows Aide on startup and switches to Templates on F5", async () => {
    const setup = await createTestRenderer({ width: 90, height: 24 });
    let destroyed = false;
    try {
      const app = mountApp(setup.renderer, {
        cli: () => ({ code: 0, stdout: "TEMPLATE_LIST_OK", stderr: "" }),
      });
      setup.renderer.once("destroy", () => {
        destroyed = true;
      });

      await setup.renderOnce();
      expect(app.currentPage()).toBe(0);
      expect(setup.captureCharFrame()).toContain("Aide");

      setup.mockInput.pressKey(KeyCodes.F5);
      await setup.renderOnce();
      expect(app.currentPage()).toBe(4);
      expect(setup.captureCharFrame()).toContain("Templates");
      expect(setup.captureCharFrame()).toContain("TEMPLATE_LIST_OK");
    } finally {
      setup.renderer.destroy();
    }
    expect(destroyed).toBe(true);
  });

  test("pressing q destroys the renderer", async () => {
    const setup = await createTestRenderer({ width: 90, height: 24 });
    let destroyed = false;
    try {
      mountApp(setup.renderer, { cli: () => ({ code: 0, stdout: "", stderr: "" }) });
      setup.renderer.once("destroy", () => {
        destroyed = true;
      });
      await setup.renderOnce();

      setup.mockInput.pressKey("q");
      expect(destroyed).toBe(true);
    } finally {
      setup.renderer.destroy();
    }
  });
});
