import { existsSync } from "node:fs";
import { spawnSync } from "node:child_process";

export interface CliResult {
  code: number;
  stdout: string;
  stderr: string;
}

export function getBin(): string {
  const bin = process.env.SCAFFOLD_BIN;
  if (!bin || !existsSync(bin)) {
    throw new Error(
      `SCAFFOLD_BIN n'est pas défini ou introuvable (${bin ?? "vide"}). Relance via le binaire scaffold.`,
    );
  }
  return bin;
}

export function runCli(args: string[], cwd: string): CliResult {
  try {
    const result = spawnSync(getBin(), args, {
      cwd,
      encoding: "utf8",
      env: process.env,
      stdio: ["ignore", "pipe", "pipe"],
      maxBuffer: 8 * 1024 * 1024,
    });
    return {
      code: result.status ?? 1,
      stdout: result.stdout ?? "",
      stderr: result.stderr ?? "",
    };
  } catch (error) {
    return {
      code: 1,
      stdout: "",
      stderr: error instanceof Error ? error.message : String(error),
    };
  }
}

export function getCommandLines(): string[] {
  return runCli(["--help"], process.env.SCAFFOLDER_CWD || process.cwd())
    .stdout.split(/\r?\n/)
    .map((line) => line.trimEnd())
    .filter((line) => line.trim().length > 0);
}

export function runTemplate(
  template: string,
  name: string,
  config: Record<string, string>,
  cwd: string,
): CliResult {
  const args = ["new", "--template", template, "--name", name, "--silent"];
  const flagMap: Record<string, string> = {
    auth: "--auth",
    db: "--db",
    arch: "--arch",
    framework: "--framework",
  };
  for (const [key, flag] of Object.entries(flagMap)) {
    const value = config[key];
    if (value && value !== "none") args.push(flag, value);
  }
  if (config.docker === "true") args.push("--docker");
  if (config.ci === "true") args.push("--ci");
  if (config.noGit === "true") args.push("--no-git");
  return runCli(args, cwd);
}
