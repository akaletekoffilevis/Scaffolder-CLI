import { describe, expect, test } from "bun:test";
import { getBin, getCommandLines, runCli } from "./bridge";

const bin = process.env.SCAFFOLD_BIN;
const hasBin = Boolean(bin && (await Bun.file(bin).exists()));

describe("getBin", () => {
  test("throws a clear error mentioning SCAFFOLD_BIN when unset or missing", () => {
    const previous = process.env.SCAFFOLD_BIN;
    try {
      delete process.env.SCAFFOLD_BIN;
      expect(() => getBin()).toThrow(/SCAFFOLD_BIN/);
      process.env.SCAFFOLD_BIN = "C:\\definitely\\missing\\scaffold.exe";
      expect(() => getBin()).toThrow(/SCAFFOLD_BIN/);
    } finally {
      if (previous === undefined) delete process.env.SCAFFOLD_BIN;
      else process.env.SCAFFOLD_BIN = previous;
    }
  });
});

describe("runCli", () => {
  test.skipIf(!hasBin)("--version returns Scaffolder v via the host binary", () => {
    const result = runCli(["--version"], process.cwd());
    expect(result.code).toBe(0);
    expect(result.stdout).toContain("Scaffolder v");
  });

  test.skipIf(!hasBin)("--help returns command documentation lines", () => {
    const result = runCli(["--help"], process.cwd());
    expect(result.code).toBe(0);
    expect(result.stdout).toContain("--help");
    expect(getCommandLines().length).toBeGreaterThan(5);
  });
});
